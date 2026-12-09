using Microsoft.Data.SqlClient;
using NekoCafeAPI.Data;
using NekoCafeAPI.Models;

namespace NekoCafeAPI.Services;

public class GatoService
{
    private readonly DbConnectionFactory _db;
    private readonly BitacoraService _bitacora;

    public GatoService(DbConnectionFactory db, BitacoraService bitacora)
    {
        _db = db;
        _bitacora = bitacora;
    }

    public async Task<List<GatoResponseDto>> ListarAsync(string? nombre, string? estado, int? idRaza)
    {
        var lista = new List<GatoResponseDto>();

        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();

        var sql = @"
            SELECT g.IdGato, g.Nombre, g.IdRaza, r.Nombre AS RazaNombre, r.ImagenRuta,
                   g.FechaNacimiento, g.Sexo, g.Estado, g.FechaIngreso
            FROM Gatos g
            INNER JOIN Razas r ON r.IdRaza = g.IdRaza
            WHERE (@Nombre IS NULL OR g.Nombre LIKE @Nombre)
              AND (@Estado IS NULL OR g.Estado = @Estado)
              AND (@IdRaza IS NULL OR g.IdRaza = @IdRaza)
            ORDER BY g.IdGato DESC";

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Nombre", string.IsNullOrWhiteSpace(nombre) ? DBNull.Value : $"%{nombre.Trim()}%");
        cmd.Parameters.AddWithValue("@Estado", string.IsNullOrWhiteSpace(estado) ? DBNull.Value : estado.Trim());
        cmd.Parameters.AddWithValue("@IdRaza", (object?)idRaza ?? DBNull.Value);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            lista.Add(MapearGato(reader));
        }

        return lista;
    }

    public async Task<GatoResponseDto?> ObtenerPorIdAsync(int id)
    {
        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();

        var sql = @"
            SELECT g.IdGato, g.Nombre, g.IdRaza, r.Nombre AS RazaNombre, r.ImagenRuta,
                   g.FechaNacimiento, g.Sexo, g.Estado, g.FechaIngreso
            FROM Gatos g
            INNER JOIN Razas r ON r.IdRaza = g.IdRaza
            WHERE g.IdGato = @IdGato";

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@IdGato", id);

        await using var reader = await cmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
        {
            return null;
        }

        return MapearGato(reader);
    }

    public async Task<(bool Ok, int StatusCode, string Error, GatoResponseDto? Creado)> CrearAsync(GatoWriteDto dto, int? idUsuario)
    {
        var nombre = dto.Nombre.Trim();
        var sexo = dto.Sexo.Trim().ToUpperInvariant();
        var estado = dto.Estado.Trim();

        if (dto.FechaNacimiento.HasValue && dto.FechaNacimiento.Value.Date > DateTime.Today)
        {
            return (false, StatusCodes.Status400BadRequest, "La fecha de nacimiento no puede ser futura.", null);
        }

        if (dto.FechaNacimiento.HasValue && dto.FechaNacimiento.Value.Date > dto.FechaIngreso.Date)
        {
            return (false, StatusCodes.Status400BadRequest, "La fecha de ingreso no puede ser anterior a la de nacimiento.", null);
        }

        if (string.Equals(estado, "Adoptado", StringComparison.OrdinalIgnoreCase))
        {
            return (false, StatusCodes.Status400BadRequest, "Un gato nuevo no puede registrarse como Adoptado. Registre una adopción.", null);
        }

        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();

        using var razaCmd = new SqlCommand("SELECT COUNT(1) FROM Razas WHERE IdRaza = @IdRaza", conn);
        razaCmd.Parameters.AddWithValue("@IdRaza", dto.IdRaza);
        if (Convert.ToInt32(await razaCmd.ExecuteScalarAsync()) == 0)
        {
            return (false, StatusCodes.Status400BadRequest, "La raza indicada no existe.", null);
        }

        var sql = @"
            INSERT INTO Gatos (Nombre, IdRaza, FechaNacimiento, Sexo, Estado, FechaIngreso)
            OUTPUT INSERTED.IdGato
            VALUES (@Nombre, @IdRaza, @FechaNacimiento, @Sexo, @Estado, @FechaIngreso)";

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Nombre", nombre);
        cmd.Parameters.AddWithValue("@IdRaza", dto.IdRaza);
        cmd.Parameters.AddWithValue("@FechaNacimiento", (object?)dto.FechaNacimiento?.Date ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Sexo", sexo);
        cmd.Parameters.AddWithValue("@Estado", estado);
        cmd.Parameters.AddWithValue("@FechaIngreso", dto.FechaIngreso.Date);

        var nuevoId = Convert.ToInt32(await cmd.ExecuteScalarAsync());

        await _bitacora.RegistrarAsync(idUsuario, "CREAR", "Gatos", $"Registró al gato '{nombre}' (ID {nuevoId})", conn);

        var creado = await ObtenerPorIdAsync(nuevoId);
        return (true, StatusCodes.Status201Created, string.Empty, creado);
    }

    public async Task<(bool Ok, int StatusCode, string Error)> ActualizarAsync(int id, GatoWriteDto dto, int? idUsuario)
    {
        var nombre = dto.Nombre.Trim();
        var sexo = dto.Sexo.Trim().ToUpperInvariant();
        var estado = dto.Estado.Trim();

        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();

        using var razaCmd = new SqlCommand("SELECT COUNT(1) FROM Razas WHERE IdRaza = @IdRaza", conn);
        razaCmd.Parameters.AddWithValue("@IdRaza", dto.IdRaza);
        if (Convert.ToInt32(await razaCmd.ExecuteScalarAsync()) == 0)
        {
            return (false, StatusCodes.Status400BadRequest, "La raza indicada no existe.");
        }

        var sql = @"
            UPDATE Gatos
            SET Nombre = @Nombre,
                IdRaza = @IdRaza,
                FechaNacimiento = @FechaNacimiento,
                Sexo = @Sexo,
                Estado = @Estado,
                FechaIngreso = @FechaIngreso
            WHERE IdGato = @IdGato";

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@IdGato", id);
        cmd.Parameters.AddWithValue("@Nombre", nombre);
        cmd.Parameters.AddWithValue("@IdRaza", dto.IdRaza);
        cmd.Parameters.AddWithValue("@FechaNacimiento", (object?)dto.FechaNacimiento?.Date ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Sexo", sexo);
        cmd.Parameters.AddWithValue("@Estado", estado);
        cmd.Parameters.AddWithValue("@FechaIngreso", dto.FechaIngreso.Date);

        var filas = await cmd.ExecuteNonQueryAsync();
        if (filas == 0)
        {
            return (false, StatusCodes.Status404NotFound, "No se encontró el gato solicitado.");
        }

        await _bitacora.RegistrarAsync(idUsuario, "ACTUALIZAR", "Gatos", $"Actualizó al gato '{nombre}' (ID {id}, Estado: {estado})", conn);

        return (true, StatusCodes.Status204NoContent, string.Empty);
    }

    public async Task<(bool Ok, int StatusCode, string Error)> EliminarAsync(int id, int? idUsuario)
    {
        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();

        using var cmd = new SqlCommand("DELETE FROM Gatos WHERE IdGato = @IdGato", conn);
        cmd.Parameters.AddWithValue("@IdGato", id);

        try
        {
            var filas = await cmd.ExecuteNonQueryAsync();
            if (filas == 0)
            {
                return (false, StatusCodes.Status404NotFound, "No se encontró el gato solicitado.");
            }

            await _bitacora.RegistrarAsync(idUsuario, "ELIMINAR", "Gatos", $"Eliminó al gato con ID {id}", conn);
            return (true, StatusCodes.Status204NoContent, string.Empty);
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            return (false, StatusCodes.Status409Conflict, "No se puede eliminar el gato porque tiene registros asociados (por ejemplo, adopciones).");
        }
    }

    private static GatoResponseDto MapearGato(SqlDataReader reader)
    {
        return new GatoResponseDto
        {
            IdGato = reader.GetInt32(0),
            Nombre = reader.GetString(1),
            IdRaza = reader.GetInt32(2),
            RazaNombre = reader.GetString(3),
            ImagenRuta = reader.IsDBNull(4) ? null : reader.GetString(4),
            FechaNacimiento = reader.IsDBNull(5) ? null : reader.GetDateTime(5),
            Sexo = reader.GetString(6),
            Estado = reader.GetString(7),
            FechaIngreso = reader.GetDateTime(8)
        };
    }
}