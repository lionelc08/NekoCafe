using System.Text;
using Microsoft.Data.SqlClient;
using NekoCafeAPI.Data;

namespace NekoCafeAPI.Services;

public class ReporteService
{
    private readonly DbConnectionFactory _db;

    public ReporteService(DbConnectionFactory db)
    {
        _db = db;
    }

    public async Task<(bool Ok, int StatusCode, string Error, byte[]? CsvBytes, string FileName)> GenerarCsvAsync(
        string nombreReporte,
        DateTime? desde,
        DateTime? hasta,
        string? estado,
        int? idRaza,
        string? proveedor)
    {
        var clave = (nombreReporte ?? string.Empty).Trim().ToLowerInvariant();
        var sb = new StringBuilder();

        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();

        switch (clave)
        {
            case "adopciones":
                sb.AppendLine("IdAdopcion,Fecha,Gato,Raza,Cliente,Cedula,RegistradoPor,Observaciones");
                using (var cmd = new SqlCommand(
                    @"SELECT IdAdopcion, Fecha, Gato, Raza, Cliente, Cedula, RegistradoPor, Observaciones
                      FROM vw_Adopciones
                      WHERE (@Desde IS NULL OR Fecha >= @Desde)
                        AND (@Hasta IS NULL OR Fecha <= @Hasta)
                      ORDER BY Fecha DESC, IdAdopcion DESC",
                    conn))
                {
                    cmd.Parameters.AddWithValue("@Desde", (object?)desde?.Date ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Hasta", (object?)hasta?.Date ?? DBNull.Value);
                    await using var reader = await cmd.ExecuteReaderAsync();
                    while (await reader.ReadAsync())
                    {
                        sb.AppendLine(LineaCsv(
                            reader.GetInt32(0),
                            reader.GetDateTime(1).ToString("yyyy-MM-dd"),
                            reader.GetString(2),
                            reader.GetString(3),
                            reader.GetString(4),
                            reader.GetString(5),
                            reader.GetString(6),
                            reader.IsDBNull(7) ? string.Empty : reader.GetString(7)));
                    }
                }
                return (true, StatusCodes.Status200OK, string.Empty, Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray(), "reporte_adopciones.csv");

            case "gatos":
                sb.AppendLine("IdGato,Nombre,Raza,Sexo,Estado,FechaNacimiento,FechaIngreso");
                using (var cmd = new SqlCommand(
                    @"SELECT g.IdGato, g.Nombre, r.Nombre AS Raza, g.Sexo, g.Estado, g.FechaNacimiento, g.FechaIngreso
                      FROM Gatos g
                      INNER JOIN Razas r ON r.IdRaza = g.IdRaza
                      WHERE (@Estado IS NULL OR g.Estado = @Estado)
                        AND (@IdRaza IS NULL OR g.IdRaza = @IdRaza)
                      ORDER BY g.IdGato ASC",
                    conn))
                {
                    cmd.Parameters.AddWithValue("@Estado", string.IsNullOrWhiteSpace(estado) ? DBNull.Value : estado.Trim());
                    cmd.Parameters.AddWithValue("@IdRaza", (object?)idRaza ?? DBNull.Value);
                    await using var reader = await cmd.ExecuteReaderAsync();
                    while (await reader.ReadAsync())
                    {
                        sb.AppendLine(LineaCsv(
                            reader.GetInt32(0),
                            reader.GetString(1),
                            reader.GetString(2),
                            reader.GetString(3),
                            reader.GetString(4),
                            reader.IsDBNull(5) ? string.Empty : reader.GetDateTime(5).ToString("yyyy-MM-dd"),
                            reader.GetDateTime(6).ToString("yyyy-MM-dd")));
                    }
                }
                return (true, StatusCodes.Status200OK, string.Empty, Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray(), "reporte_gatos.csv");

            case "reservas":
                sb.AppendLine("IdReserva,Fecha,Hora,Cliente,Cedula,CantidadPersonas,Estado");
                using (var cmd = new SqlCommand(
                    @"SELECT r.IdReserva, r.Fecha, r.Hora, c.Nombre, c.Cedula, r.CantidadPersonas, r.Estado
                      FROM Reservas r
                      INNER JOIN Clientes c ON c.IdCliente = r.IdCliente
                      WHERE (@Desde IS NULL OR r.Fecha >= @Desde)
                        AND (@Hasta IS NULL OR r.Fecha <= @Hasta)
                      ORDER BY r.Fecha DESC, r.Hora ASC",
                    conn))
                {
                    cmd.Parameters.AddWithValue("@Desde", (object?)desde?.Date ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Hasta", (object?)hasta?.Date ?? DBNull.Value);
                    await using var reader = await cmd.ExecuteReaderAsync();
                    while (await reader.ReadAsync())
                    {
                        sb.AppendLine(LineaCsv(
                            reader.GetInt32(0),
                            reader.GetDateTime(1).ToString("yyyy-MM-dd"),
                            reader.GetTimeSpan(2).ToString(@"hh\:mm\:ss"),
                            reader.GetString(3),
                            reader.GetString(4),
                            reader.GetInt32(5),
                            reader.GetString(6)));
                    }
                }
                return (true, StatusCodes.Status200OK, string.Empty, Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray(), "reporte_reservas.csv");

            case "inventario-bajo":
                sb.AppendLine("IdProducto,Nombre,Categoria,Precio,Stock");
                using (var cmd = new SqlCommand(
                    @"SELECT IdProducto, Nombre, Categoria, Precio, Stock
                      FROM Productos
                      WHERE Stock < @StockLimite
                      ORDER BY Stock ASC, Nombre ASC",
                    conn))
                {
                    cmd.Parameters.AddWithValue("@StockLimite", 10);
                    await using var reader = await cmd.ExecuteReaderAsync();
                    while (await reader.ReadAsync())
                    {
                        sb.AppendLine(LineaCsv(
                            reader.GetInt32(0),
                            reader.GetString(1),
                            reader.GetString(2),
                            reader.GetDecimal(3).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture),
                            reader.GetInt32(4)));
                    }
                }
                return (true, StatusCodes.Status200OK, string.Empty, Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray(), "reporte_inventario_bajo.csv");

            case "pedidos":
                sb.AppendLine("IdPedido,FechaPedido,FechaEntrega,Proveedor,Estado,Producto,Cantidad,CostoUnitario,Subtotal,PedidoPor");
                using (var cmd = new SqlCommand(
                    @"SELECT IdPedido, FechaPedido, FechaEntrega, Proveedor, Estado, Producto, Cantidad, CostoUnitario, Subtotal, PedidoPor
                      FROM vw_PedidosRestock
                      WHERE (@Proveedor IS NULL OR Proveedor LIKE @Proveedor)
                        AND (@Desde IS NULL OR FechaPedido >= @Desde)
                        AND (@Hasta IS NULL OR FechaPedido <= @Hasta)
                        AND (@Estado IS NULL OR Estado = @Estado)
                      ORDER BY IdPedido DESC, Producto ASC",
                    conn))
                {
                    cmd.Parameters.AddWithValue("@Proveedor", string.IsNullOrWhiteSpace(proveedor) ? DBNull.Value : $"%{proveedor.Trim()}%");
                    cmd.Parameters.AddWithValue("@Desde", (object?)desde?.Date ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Hasta", (object?)hasta?.Date ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Estado", string.IsNullOrWhiteSpace(estado) ? DBNull.Value : estado.Trim());
                    await using var reader = await cmd.ExecuteReaderAsync();
                    while (await reader.ReadAsync())
                    {
                        sb.AppendLine(LineaCsv(
                            reader.GetInt32(0),
                            reader.GetDateTime(1).ToString("yyyy-MM-dd"),
                            reader.IsDBNull(2) ? string.Empty : reader.GetDateTime(2).ToString("yyyy-MM-dd"),
                            reader.GetString(3),
                            reader.GetString(4),
                            reader.GetString(5),
                            reader.GetInt32(6),
                            reader.GetDecimal(7).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture),
                            reader.GetDecimal(8).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture),
                            reader.GetString(9)));
                    }
                }
                return (true, StatusCodes.Status200OK, string.Empty, Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray(), "reporte_pedidos.csv");

            default:
                return (false, StatusCodes.Status400BadRequest, "Reporte no válido. Use: adopciones, gatos, reservas, inventario-bajo o pedidos.", null, string.Empty);
        }
    }

    private static string LineaCsv(params object?[] campos)
    {
        return string.Join(",", campos.Select(EscaparCampo));
    }

    private static string EscaparCampo(object? valor)
    {
        var texto = valor?.ToString() ?? string.Empty;
        if (texto.Contains('"') || texto.Contains(',') || texto.Contains('\n') || texto.Contains('\r'))
        {
            return $"\"{texto.Replace("\"", "\"\"")}\"";
        }
        return texto;
    }
}