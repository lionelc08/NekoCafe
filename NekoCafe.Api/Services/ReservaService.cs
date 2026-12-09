using System.Globalization;
using Microsoft.Data.SqlClient;
using NekoCafeAPI.Data;
using NekoCafeAPI.Models;

namespace NekoCafeAPI.Services;

public class ReservaService
{
    // Horario en que el café recibe reservas (el mismo que usa el formulario público).
    private static readonly TimeSpan HoraApertura = new(9, 0, 0);
    private static readonly TimeSpan HoraCierre = new(20, 0, 0);

    /// <summary>
    /// Valida la hora y la fecha de una reserva. Devuelve null si todo está bien, o el mensaje de error.
    /// exigirFechaFutura: true al crear; false al editar (para poder cerrar reservas que ya pasaron).
    /// </summary>
    public static string? ValidarHorario(string? horaTexto, DateTime fecha, bool exigirFechaFutura, out TimeSpan hora)
    {
        if (!TimeSpan.TryParse(horaTexto, CultureInfo.InvariantCulture, out hora))
            return "La hora debe tener un formato válido (ej. 15:00 o 15:00:00).";

        // TimeSpan acepta duraciones como "3.00:00:00" (3 días); la columna TIME de SQL solo acepta 00:00-23:59.
        if (hora < TimeSpan.Zero || hora >= TimeSpan.FromDays(1))
            return "La hora debe estar entre 00:00 y 23:59.";

        if (hora < HoraApertura || hora > HoraCierre)
            return $"El café recibe reservas de {HoraApertura:hh\\:mm} a {HoraCierre:hh\\:mm}.";

        if (exigirFechaFutura && fecha.Date < DateTime.Today)
            return "La fecha de reserva no puede ser anterior a hoy.";

        return null;
    }

    private readonly DbConnectionFactory _db;
    private readonly BitacoraService _bitacora;

    public ReservaService(DbConnectionFactory db, BitacoraService bitacora)
    {
        _db = db;
        _bitacora = bitacora;
    }

    public async Task<List<ReservaResponseDto>> ListarAsync(DateTime? fecha, string? estado)
    {
        var lista = new List<ReservaResponseDto>();

        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();

        var sql = @"
            SELECT r.IdReserva, r.IdCliente, c.Nombre, c.Cedula,
                   r.Fecha, r.Hora, r.CantidadPersonas, r.Estado
            FROM Reservas r
            INNER JOIN Clientes c ON c.IdCliente = r.IdCliente
            WHERE (@Fecha IS NULL OR r.Fecha = @Fecha)
              AND (@Estado IS NULL OR r.Estado = @Estado)
            ORDER BY r.Fecha DESC, r.Hora ASC";

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Fecha", (object?)fecha?.Date ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Estado", string.IsNullOrWhiteSpace(estado) ? DBNull.Value : estado.Trim());

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            lista.Add(MapearReserva(reader));
        }

        return lista;
    }

    public async Task<ReservaResponseDto?> ObtenerPorIdAsync(int id)
    {
        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();

        var sql = @"
            SELECT r.IdReserva, r.IdCliente, c.Nombre, c.Cedula,
                   r.Fecha, r.Hora, r.CantidadPersonas, r.Estado
            FROM Reservas r
            INNER JOIN Clientes c ON c.IdCliente = r.IdCliente
            WHERE r.IdReserva = @IdReserva";

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@IdReserva", id);

        await using var reader = await cmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
        {
            return null;
        }

        return MapearReserva(reader);
    }

    public async Task<(bool Ok, int StatusCode, string Error, ReservaResponseDto? Creada)> CrearAsync(ReservaWriteDto dto, int? idUsuario)
    {
        var errorHorario = ValidarHorario(dto.Hora, dto.Fecha, exigirFechaFutura: true, out var horaSpan);
        if (errorHorario != null)
        {
            return (false, StatusCodes.Status400BadRequest, errorHorario, null);
        }

        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();

        using var cliCmd = new SqlCommand("SELECT COUNT(1) FROM Clientes WHERE IdCliente = @IdCliente", conn);
        cliCmd.Parameters.AddWithValue("@IdCliente", dto.IdCliente);
        if (Convert.ToInt32(await cliCmd.ExecuteScalarAsync()) == 0)
        {
            return (false, StatusCodes.Status400BadRequest, "El cliente indicado no existe.", null);
        }

        var estado = dto.Estado.Trim();
        var sql = @"
            INSERT INTO Reservas (IdCliente, Fecha, Hora, CantidadPersonas, Estado)
            OUTPUT INSERTED.IdReserva
            VALUES (@IdCliente, @Fecha, @Hora, @CantidadPersonas, @Estado)";

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@IdCliente", dto.IdCliente);
        cmd.Parameters.AddWithValue("@Fecha", dto.Fecha.Date);
        cmd.Parameters.AddWithValue("@Hora", horaSpan);
        cmd.Parameters.AddWithValue("@CantidadPersonas", dto.CantidadPersonas);
        cmd.Parameters.AddWithValue("@Estado", estado);

        var nuevoId = Convert.ToInt32(await cmd.ExecuteScalarAsync());

        await _bitacora.RegistrarAsync(idUsuario, "CREAR", "Reservas", $"Creó reserva ID {nuevoId} para cliente {dto.IdCliente} el {dto.Fecha:yyyy-MM-dd}", conn);

        var creada = await ObtenerPorIdAsync(nuevoId);
        return (true, StatusCodes.Status201Created, string.Empty, creada);
    }

    public async Task<(bool Ok, int StatusCode, string Error)> ActualizarAsync(int id, ReservaWriteDto dto, int? idUsuario)
    {
        var errorHorario = ValidarHorario(dto.Hora, dto.Fecha, exigirFechaFutura: false, out var horaSpan);
        if (errorHorario != null)
        {
            return (false, StatusCodes.Status400BadRequest, errorHorario);
        }

        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();

        using var cliCmd = new SqlCommand("SELECT COUNT(1) FROM Clientes WHERE IdCliente = @IdCliente", conn);
        cliCmd.Parameters.AddWithValue("@IdCliente", dto.IdCliente);
        if (Convert.ToInt32(await cliCmd.ExecuteScalarAsync()) == 0)
        {
            return (false, StatusCodes.Status400BadRequest, "El cliente indicado no existe.");
        }

        var estado = dto.Estado.Trim();
        var sql = @"
            UPDATE Reservas
            SET IdCliente = @IdCliente,
                Fecha = @Fecha,
                Hora = @Hora,
                CantidadPersonas = @CantidadPersonas,
                Estado = @Estado
            WHERE IdReserva = @IdReserva";

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@IdReserva", id);
        cmd.Parameters.AddWithValue("@IdCliente", dto.IdCliente);
        cmd.Parameters.AddWithValue("@Fecha", dto.Fecha.Date);
        cmd.Parameters.AddWithValue("@Hora", horaSpan);
        cmd.Parameters.AddWithValue("@CantidadPersonas", dto.CantidadPersonas);
        cmd.Parameters.AddWithValue("@Estado", estado);

        var filas = await cmd.ExecuteNonQueryAsync();
        if (filas == 0)
        {
            return (false, StatusCodes.Status404NotFound, "No se encontró la reserva solicitada.");
        }

        await _bitacora.RegistrarAsync(idUsuario, "ACTUALIZAR", "Reservas", $"Actualizó reserva ID {id} (Estado: {estado})", conn);

        return (true, StatusCodes.Status204NoContent, string.Empty);
    }

    public async Task<(bool Ok, int StatusCode, string Error)> EliminarAsync(int id, int? idUsuario)
    {
        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();

        using var cmd = new SqlCommand("DELETE FROM Reservas WHERE IdReserva = @IdReserva", conn);
        cmd.Parameters.AddWithValue("@IdReserva", id);

        var filas = await cmd.ExecuteNonQueryAsync();
        if (filas == 0)
        {
            return (false, StatusCodes.Status404NotFound, "No se encontró la reserva solicitada.");
        }

        await _bitacora.RegistrarAsync(idUsuario, "ELIMINAR", "Reservas", $"Eliminó reserva ID {id}", conn);

        return (true, StatusCodes.Status204NoContent, string.Empty);
    }

    private static ReservaResponseDto MapearReserva(SqlDataReader reader)
    {
        var timeSpan = reader.GetTimeSpan(5);
        return new ReservaResponseDto
        {
            IdReserva = reader.GetInt32(0),
            IdCliente = reader.GetInt32(1),
            ClienteNombre = reader.GetString(2),
            ClienteCedula = reader.GetString(3),
            Fecha = reader.GetDateTime(4),
            Hora = timeSpan.ToString(@"hh\:mm\:ss"),
            CantidadPersonas = reader.GetInt32(6),
            Estado = reader.GetString(7)
        };
    }
}