using Microsoft.Data.SqlClient;
using NekoCafeAPI.Data;
using NekoCafeAPI.Models;

namespace NekoCafeAPI.Services;

public class PedidoService
{
    private readonly DbConnectionFactory _db;
    private readonly BitacoraService _bitacora;

    public PedidoService(DbConnectionFactory db, BitacoraService bitacora)
    {
        _db = db;
        _bitacora = bitacora;
    }

    public async Task<List<PedidoResponseDto>> ListarAsync(string? estado, string? proveedor)
    {
        var pedidosMap = new Dictionary<int, PedidoResponseDto>();

        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();

        var sql = @"
            SELECT p.IdPedido, p.IdUsuario, u.NombreCompleto AS PedidoPor,
                   p.Proveedor, p.FechaPedido, p.FechaEntrega, p.Estado,
                   d.IdDetalle, d.IdProducto, pr.Nombre AS ProductoNombre,
                   d.Cantidad, d.CostoUnitario
            FROM PedidosRestock p
            INNER JOIN Usuarios u ON u.IdUsuario = p.IdUsuario
            LEFT JOIN DetallePedido d ON d.IdPedido = p.IdPedido
            LEFT JOIN Productos pr ON pr.IdProducto = d.IdProducto
            WHERE (@Estado IS NULL OR p.Estado = @Estado)
              AND (@Proveedor IS NULL OR p.Proveedor LIKE @Proveedor)
            ORDER BY p.IdPedido DESC, d.IdDetalle ASC";

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Estado", string.IsNullOrWhiteSpace(estado) ? DBNull.Value : estado.Trim());
        cmd.Parameters.AddWithValue("@Proveedor", string.IsNullOrWhiteSpace(proveedor) ? DBNull.Value : $"%{proveedor.Trim()}%");

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            var idPedido = reader.GetInt32(0);
            if (!pedidosMap.TryGetValue(idPedido, out var pedido))
            {
                pedido = new PedidoResponseDto
                {
                    IdPedido = idPedido,
                    IdUsuario = reader.GetInt32(1),
                    PedidoPor = reader.GetString(2),
                    Proveedor = reader.GetString(3),
                    FechaPedido = reader.GetDateTime(4),
                    FechaEntrega = reader.IsDBNull(5) ? null : reader.GetDateTime(5),
                    Estado = reader.GetString(6)
                };
                pedidosMap[idPedido] = pedido;
            }

            if (!reader.IsDBNull(7))
            {
                var cant = reader.GetInt32(10);
                var costo = reader.GetDecimal(11);
                pedido.Detalles.Add(new DetallePedidoResponseDto
                {
                    IdDetalle = reader.GetInt32(7),
                    IdProducto = reader.GetInt32(8),
                    ProductoNombre = reader.GetString(9),
                    Cantidad = cant,
                    CostoUnitario = costo,
                    Subtotal = cant * costo
                });
            }
        }

        foreach (var p in pedidosMap.Values)
        {
            p.Total = p.Detalles.Sum(x => x.Subtotal);
        }

        return pedidosMap.Values.ToList();
    }

    public async Task<PedidoResponseDto?> ObtenerPorIdAsync(int id)
    {
        var todos = await ListarAsync(null, null);
        return todos.FirstOrDefault(x => x.IdPedido == id);
    }

    public async Task<(bool Ok, int StatusCode, string Error, PedidoResponseDto? Creado)> CrearAsync(PedidoCreateDto dto, int idUsuario)
    {
        var proveedor = dto.Proveedor.Trim();
        var fechaPedido = (dto.FechaPedido ?? DateTime.Today).Date;

        var consolidado = dto.Detalles
            .GroupBy(d => d.IdProducto)
            .Select(g => new
            {
                IdProducto = g.Key,
                Cantidad = g.Sum(x => x.Cantidad),
                CostoUnitario = Math.Round(g.Last().CostoUnitario, 2)
            })
            .ToList();

        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();
        await using var tx = (SqlTransaction)await conn.BeginTransactionAsync();

        try
        {
            foreach (var item in consolidado)
            {
                using var prodCmd = new SqlCommand("SELECT COUNT(1) FROM Productos WHERE IdProducto = @IdProducto", conn, tx);
                prodCmd.Parameters.AddWithValue("@IdProducto", item.IdProducto);
                if (Convert.ToInt32(await prodCmd.ExecuteScalarAsync()) == 0)
                {
                    await tx.RollbackAsync();
                    return (false, StatusCodes.Status400BadRequest, $"El producto con ID {item.IdProducto} no existe.", null);
                }
            }

            int nuevoId;
            using (var pedCmd = new SqlCommand(
                @"INSERT INTO PedidosRestock (IdUsuario, Proveedor, FechaPedido, FechaEntrega, Estado)
                  OUTPUT INSERTED.IdPedido
                  VALUES (@IdUsuario, @Proveedor, @FechaPedido, NULL, 'Pendiente')",
                conn, tx))
            {
                pedCmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
                pedCmd.Parameters.AddWithValue("@Proveedor", proveedor);
                pedCmd.Parameters.AddWithValue("@FechaPedido", fechaPedido);

                nuevoId = Convert.ToInt32(await pedCmd.ExecuteScalarAsync());
            }

            foreach (var item in consolidado)
            {
                using var detCmd = new SqlCommand(
                    @"INSERT INTO DetallePedido (IdPedido, IdProducto, Cantidad, CostoUnitario)
                      VALUES (@IdPedido, @IdProducto, @Cantidad, @CostoUnitario)",
                    conn, tx);
                detCmd.Parameters.AddWithValue("@IdPedido", nuevoId);
                detCmd.Parameters.AddWithValue("@IdProducto", item.IdProducto);
                detCmd.Parameters.AddWithValue("@Cantidad", item.Cantidad);
                detCmd.Parameters.AddWithValue("@CostoUnitario", item.CostoUnitario);
                await detCmd.ExecuteNonQueryAsync();
            }

            await _bitacora.RegistrarAsync(idUsuario, "CREAR_PEDIDO", "Pedidos", $"Creó pedido #{nuevoId} a '{proveedor}'", conn, tx);

            await tx.CommitAsync();

            var creado = await ObtenerPorIdAsync(nuevoId);
            return (true, StatusCodes.Status201Created, string.Empty, creado);
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task<(bool Ok, int StatusCode, string Error)> RecibirAsync(int idPedido, int idUsuario)
    {
        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();
        await using var tx = (SqlTransaction)await conn.BeginTransactionAsync();

        try
        {
            string? estadoActual = null;
            using (var estCmd = new SqlCommand("SELECT Estado FROM PedidosRestock WHERE IdPedido = @IdPedido", conn, tx))
            {
                estCmd.Parameters.AddWithValue("@IdPedido", idPedido);
                var obj = await estCmd.ExecuteScalarAsync();
                if (obj != null && obj != DBNull.Value)
                {
                    estadoActual = obj.ToString();
                }
            }

            if (estadoActual == null)
            {
                await tx.RollbackAsync();
                return (false, StatusCodes.Status404NotFound, "No se encontró el pedido indicado.");
            }

            if (!string.Equals(estadoActual, "Pendiente", StringComparison.OrdinalIgnoreCase))
            {
                await tx.RollbackAsync();
                return (false, StatusCodes.Status409Conflict, $"Solo se pueden recibir pedidos en estado Pendiente (actual: {estadoActual}).");
            }

            var items = new List<(int IdProducto, int Cantidad)>();
            using (var detCmd = new SqlCommand("SELECT IdProducto, Cantidad FROM DetallePedido WHERE IdPedido = @IdPedido", conn, tx))
            {
                detCmd.Parameters.AddWithValue("@IdPedido", idPedido);
                await using var reader = await detCmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    items.Add((reader.GetInt32(0), reader.GetInt32(1)));
                }
            }

            foreach (var item in items)
            {
                using var updProdCmd = new SqlCommand(
                    "UPDATE Productos SET Stock = Stock + @Cantidad WHERE IdProducto = @IdProducto",
                    conn, tx);
                updProdCmd.Parameters.AddWithValue("@Cantidad", item.Cantidad);
                updProdCmd.Parameters.AddWithValue("@IdProducto", item.IdProducto);
                await updProdCmd.ExecuteNonQueryAsync();
            }

            using (var updPedCmd = new SqlCommand(
                "UPDATE PedidosRestock SET Estado = 'Recibido', FechaEntrega = @FechaEntrega WHERE IdPedido = @IdPedido",
                conn, tx))
            {
                updPedCmd.Parameters.AddWithValue("@FechaEntrega", DateTime.Today);
                updPedCmd.Parameters.AddWithValue("@IdPedido", idPedido);
                await updPedCmd.ExecuteNonQueryAsync();
            }

            await _bitacora.RegistrarAsync(idUsuario, "RECIBIR_PEDIDO", "Pedidos", $"Recibió pedido #{idPedido} y actualizó stock de productos", conn, tx);

            await tx.CommitAsync();
            return (true, StatusCodes.Status204NoContent, string.Empty);
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task<(bool Ok, int StatusCode, string Error)> CancelarAsync(int idPedido, int idUsuario)
    {
        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();
        await using var tx = (SqlTransaction)await conn.BeginTransactionAsync();

        try
        {
            string? estadoActual = null;
            using (var estCmd = new SqlCommand("SELECT Estado FROM PedidosRestock WHERE IdPedido = @IdPedido", conn, tx))
            {
                estCmd.Parameters.AddWithValue("@IdPedido", idPedido);
                var obj = await estCmd.ExecuteScalarAsync();
                if (obj != null && obj != DBNull.Value)
                {
                    estadoActual = obj.ToString();
                }
            }

            if (estadoActual == null)
            {
                await tx.RollbackAsync();
                return (false, StatusCodes.Status404NotFound, "No se encontró el pedido indicado.");
            }

            if (!string.Equals(estadoActual, "Pendiente", StringComparison.OrdinalIgnoreCase))
            {
                await tx.RollbackAsync();
                return (false, StatusCodes.Status409Conflict, $"Solo se pueden cancelar pedidos en estado Pendiente (actual: {estadoActual}).");
            }

            using (var updPedCmd = new SqlCommand(
                "UPDATE PedidosRestock SET Estado = 'Cancelado' WHERE IdPedido = @IdPedido",
                conn, tx))
            {
                updPedCmd.Parameters.AddWithValue("@IdPedido", idPedido);
                await updPedCmd.ExecuteNonQueryAsync();
            }

            await _bitacora.RegistrarAsync(idUsuario, "CANCELAR_PEDIDO", "Pedidos", $"Canceló pedido #{idPedido}", conn, tx);

            await tx.CommitAsync();
            return (true, StatusCodes.Status204NoContent, string.Empty);
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }
}