using Microsoft.Data.SqlClient;
using NekoCafeAPI.Data;
using NekoCafeAPI.Models;

namespace NekoCafeAPI.Services;

public class AdopcionService
{
    private readonly DbConnectionFactory _db;
    private readonly BitacoraService _bitacora;

    public AdopcionService(DbConnectionFactory db, BitacoraService bitacora)
    {
        _db = db;
        _bitacora = bitacora;
    }

    public async Task<List<AdopcionResponseDto>> ListarAsync()
    {
        var lista = new List<AdopcionResponseDto>();

        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();

        var sql = @"
            SELECT a.IdAdopcion, a.IdGato, g.Nombre AS GatoNombre, r.Nombre AS RazaNombre,
                   a.IdCliente, c.Nombre AS ClienteNombre, c.Cedula,
                   a.IdUsuario, u.NombreCompleto AS RegistradoPor,
                   a.Fecha, a.Observaciones, g.Estado AS EstadoGato
            FROM Adopciones a
            INNER JOIN Gatos g ON g.IdGato = a.IdGato
            INNER JOIN Razas r ON r.IdRaza = g.IdRaza
            INNER JOIN Clientes c ON c.IdCliente = a.IdCliente
            INNER JOIN Usuarios u ON u.IdUsuario = a.IdUsuario
            ORDER BY a.IdAdopcion DESC";

        using var cmd = new SqlCommand(sql, conn);
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            lista.Add(MapearAdopcion(reader));
        }

        return lista;
    }

    public async Task<AdopcionResponseDto?> ObtenerPorIdAsync(int id)
    {
        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();

        var sql = @"
            SELECT a.IdAdopcion, a.IdGato, g.Nombre AS GatoNombre, r.Nombre AS RazaNombre,
                   a.IdCliente, c.Nombre AS ClienteNombre, c.Cedula,
                   a.IdUsuario, u.NombreCompleto AS RegistradoPor,
                   a.Fecha, a.Observaciones, g.Estado AS EstadoGato
            FROM Adopciones a
            INNER JOIN Gatos g ON g.IdGato = a.IdGato
            INNER JOIN Razas r ON r.IdRaza = g.IdRaza
            INNER JOIN Clientes c ON c.IdCliente = a.IdCliente
            INNER JOIN Usuarios u ON u.IdUsuario = a.IdUsuario
            WHERE a.IdAdopcion = @IdAdopcion";

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@IdAdopcion", id);

        await using var reader = await cmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
        {
            return null;
        }

        return MapearAdopcion(reader);
    }

    public async Task<(bool Ok, int StatusCode, string Error, AdopcionResponseDto? Creada)> RegistrarAsync(AdopcionCreateDto dto, int idUsuario)
    {
        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();
        await using var tx = (SqlTransaction)await conn.BeginTransactionAsync();

        try
        {
            string? gatoNombre = null;
            string? estadoGato = null;

            using (var gatoCmd = new SqlCommand("SELECT Nombre, Estado FROM Gatos WHERE IdGato = @IdGato", conn, tx))
            {
                gatoCmd.Parameters.AddWithValue("@IdGato", dto.IdGato);
                await using var reader = await gatoCmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    gatoNombre = reader.GetString(0);
                    estadoGato = reader.GetString(1);
                }
            }

            if (gatoNombre == null)
            {
                await tx.RollbackAsync();
                return (false, StatusCodes.Status404NotFound, "El gato indicado no existe.", null);
            }

            if (!string.Equals(estadoGato, "Disponible", StringComparison.OrdinalIgnoreCase))
            {
                await tx.RollbackAsync();
                return (false, StatusCodes.Status409Conflict, $"El gato '{gatoNombre}' no está disponible (estado actual: {estadoGato}).", null);
            }

            string? clienteNombre = null;
            using (var cliCmd = new SqlCommand("SELECT Nombre FROM Clientes WHERE IdCliente = @IdCliente", conn, tx))
            {
                cliCmd.Parameters.AddWithValue("@IdCliente", dto.IdCliente);
                var obj = await cliCmd.ExecuteScalarAsync();
                if (obj != null && obj != DBNull.Value)
                {
                    clienteNombre = obj.ToString();
                }
            }

            if (clienteNombre == null)
            {
                await tx.RollbackAsync();
                return (false, StatusCodes.Status404NotFound, "El cliente indicado no existe.", null);
            }

            var fechaAdopcion = (dto.Fecha ?? DateTime.Today).Date;
            var obs = string.IsNullOrWhiteSpace(dto.Observaciones) ? null : dto.Observaciones.Trim();

            int nuevaId;
            using (var insCmd = new SqlCommand(
                @"INSERT INTO Adopciones (IdGato, IdCliente, IdUsuario, Fecha, Observaciones)
                  OUTPUT INSERTED.IdAdopcion
                  VALUES (@IdGato, @IdCliente, @IdUsuario, @Fecha, @Observaciones)",
                conn, tx))
            {
                insCmd.Parameters.AddWithValue("@IdGato", dto.IdGato);
                insCmd.Parameters.AddWithValue("@IdCliente", dto.IdCliente);
                insCmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
                insCmd.Parameters.AddWithValue("@Fecha", fechaAdopcion);
                insCmd.Parameters.AddWithValue("@Observaciones", (object?)obs ?? DBNull.Value);

                nuevaId = Convert.ToInt32(await insCmd.ExecuteScalarAsync());
            }

            using (var updGatoCmd = new SqlCommand("UPDATE Gatos SET Estado = 'Adoptado' WHERE IdGato = @IdGato", conn, tx))
            {
                updGatoCmd.Parameters.AddWithValue("@IdGato", dto.IdGato);
                await updGatoCmd.ExecuteNonQueryAsync();
            }

            await _bitacora.RegistrarAsync(
                idUsuario,
                "ADOPCION",
                "Adopciones",
                $"Gato '{gatoNombre}' (ID {dto.IdGato}) adoptado por '{clienteNombre}' (Adopción #{nuevaId})",
                conn,
                tx);

            await tx.CommitAsync();

            var creada = await ObtenerPorIdAsync(nuevaId);
            return (true, StatusCodes.Status201Created, string.Empty, creada);
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task<(bool Ok, int StatusCode, string Error)> AnularAsync(int idAdopcion, int idUsuario)
    {
        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();
        await using var tx = (SqlTransaction)await conn.BeginTransactionAsync();

        try
        {
            int idGato = 0;
            string gatoNombre = string.Empty;
            string? obsActual = null;

            using (var selCmd = new SqlCommand(
                @"SELECT a.IdGato, g.Nombre, a.Observaciones
                  FROM Adopciones a
                  INNER JOIN Gatos g ON g.IdGato = a.IdGato
                  WHERE a.IdAdopcion = @IdAdopcion",
                conn, tx))
            {
                selCmd.Parameters.AddWithValue("@IdAdopcion", idAdopcion);
                await using var reader = await selCmd.ExecuteReaderAsync();
                if (!await reader.ReadAsync())
                {
                    await tx.RollbackAsync();
                    return (false, StatusCodes.Status404NotFound, "No se encontró la adopción indicada.");
                }

                idGato = reader.GetInt32(0);
                gatoNombre = reader.GetString(1);
                obsActual = reader.IsDBNull(2) ? null : reader.GetString(2);
            }

            if (!string.IsNullOrEmpty(obsActual) && obsActual.StartsWith("[ANULADA]", StringComparison.OrdinalIgnoreCase))
            {
                await tx.RollbackAsync();
                return (false, StatusCodes.Status409Conflict, "Esta adopción ya fue anulada anteriormente.");
            }

            var nuevaObs = string.IsNullOrWhiteSpace(obsActual)
                ? $"[ANULADA el {DateTime.Today:yyyy-MM-dd}]"
                : $"[ANULADA el {DateTime.Today:yyyy-MM-dd}] {obsActual}";

            using (var updAdopCmd = new SqlCommand(
                "UPDATE Adopciones SET Observaciones = @Observaciones WHERE IdAdopcion = @IdAdopcion",
                conn, tx))
            {
                updAdopCmd.Parameters.AddWithValue("@Observaciones", nuevaObs);
                updAdopCmd.Parameters.AddWithValue("@IdAdopcion", idAdopcion);
                await updAdopCmd.ExecuteNonQueryAsync();
            }

            using (var updGatoCmd = new SqlCommand(
                "UPDATE Gatos SET Estado = 'Disponible' WHERE IdGato = @IdGato",
                conn, tx))
            {
                updGatoCmd.Parameters.AddWithValue("@IdGato", idGato);
                await updGatoCmd.ExecuteNonQueryAsync();
            }

            await _bitacora.RegistrarAsync(
                idUsuario,
                "ANULAR_ADOPCION",
                "Adopciones",
                $"Anuló adopción #{idAdopcion}; gato '{gatoNombre}' (ID {idGato}) vuelve a Disponible",
                conn,
                tx);

            await tx.CommitAsync();
            return (true, StatusCodes.Status204NoContent, string.Empty);
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    private static AdopcionResponseDto MapearAdopcion(SqlDataReader reader)
    {
        return new AdopcionResponseDto
        {
            IdAdopcion = reader.GetInt32(0),
            IdGato = reader.GetInt32(1),
            GatoNombre = reader.GetString(2),
            RazaNombre = reader.GetString(3),
            IdCliente = reader.GetInt32(4),
            ClienteNombre = reader.GetString(5),
            ClienteCedula = reader.GetString(6),
            IdUsuario = reader.GetInt32(7),
            RegistradoPor = reader.GetString(8),
            Fecha = reader.GetDateTime(9),
            Observaciones = reader.IsDBNull(10) ? null : reader.GetString(10),
            EstadoGato = reader.GetString(11)
        };
    }
}