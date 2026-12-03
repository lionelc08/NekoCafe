using Microsoft.Data.SqlClient;
using NekoCafeAPI.Data;
using NekoCafeAPI.Models;

namespace NekoCafeAPI.Services;

public class ClienteService
{
    private readonly DbConnectionFactory _db;
    private readonly BitacoraService _bitacora;

    public ClienteService(DbConnectionFactory db, BitacoraService bitacora)
    {
        _db = db;
        _bitacora = bitacora;
    }

    public async Task<List<ClienteResponseDto>> ListarAsync(string? buscar)
    {
        var lista = new List<ClienteResponseDto>();

        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();

        var sql = @"
            SELECT IdCliente, Nombre, Cedula, Telefono, Correo
            FROM Clientes
            WHERE (@Buscar IS NULL
                   OR Nombre LIKE @Buscar
                   OR Cedula LIKE @Buscar
                   OR Correo LIKE @Buscar)
            ORDER BY IdCliente DESC";

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Buscar", string.IsNullOrWhiteSpace(buscar) ? DBNull.Value : $"%{buscar.Trim()}%");

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            lista.Add(new ClienteResponseDto
            {
                IdCliente = reader.GetInt32(0),
                Nombre = reader.GetString(1),
                Cedula = reader.GetString(2),
                Telefono = reader.IsDBNull(3) ? null : reader.GetString(3),
                Correo = reader.IsDBNull(4) ? null : reader.GetString(4)
            });
        }

        return lista;
    }

    public async Task<ClienteResponseDto?> ObtenerPorIdAsync(int id)
    {
        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();

        using var cmd = new SqlCommand(
            "SELECT IdCliente, Nombre, Cedula, Telefono, Correo FROM Clientes WHERE IdCliente = @IdCliente",
            conn);
        cmd.Parameters.AddWithValue("@IdCliente", id);

        await using var reader = await cmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
        {
            return null;
        }

        return new ClienteResponseDto
        {
            IdCliente = reader.GetInt32(0),
            Nombre = reader.GetString(1),
            Cedula = reader.GetString(2),
            Telefono = reader.IsDBNull(3) ? null : reader.GetString(3),
            Correo = reader.IsDBNull(4) ? null : reader.GetString(4)
        };
    }

    public async Task<(bool Ok, int StatusCode, string Error, ClienteResponseDto? Creado)> CrearAsync(ClienteWriteDto dto, int? idUsuario)
    {
        var nombre = dto.Nombre.Trim();
        var cedula = dto.Cedula.Trim();
        var telefono = string.IsNullOrWhiteSpace(dto.Telefono) ? null : dto.Telefono.Trim();
        var correo = string.IsNullOrWhiteSpace(dto.Correo) ? null : dto.Correo.Trim();

        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();

        using var checkCmd = new SqlCommand("SELECT COUNT(1) FROM Clientes WHERE Cedula = @Cedula", conn);
        checkCmd.Parameters.AddWithValue("@Cedula", cedula);
        if (Convert.ToInt32(await checkCmd.ExecuteScalarAsync()) > 0)
        {
            return (false, StatusCodes.Status409Conflict, "Ya existe un cliente registrado con esa cédula.", null);
        }

        var sql = @"
            INSERT INTO Clientes (Nombre, Cedula, Telefono, Correo)
            OUTPUT INSERTED.IdCliente
            VALUES (@Nombre, @Cedula, @Telefono, @Correo)";

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Nombre", nombre);
        cmd.Parameters.AddWithValue("@Cedula", cedula);
        cmd.Parameters.AddWithValue("@Telefono", (object?)telefono ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Correo", (object?)correo ?? DBNull.Value);

        var nuevoId = Convert.ToInt32(await cmd.ExecuteScalarAsync());

        await _bitacora.RegistrarAsync(idUsuario, "CREAR", "Clientes", $"Registró al cliente '{nombre}' ({cedula})", conn);

        return (true, StatusCodes.Status201Created, string.Empty, new ClienteResponseDto
        {
            IdCliente = nuevoId,
            Nombre = nombre,
            Cedula = cedula,
            Telefono = telefono,
            Correo = correo
        });
    }

    public async Task<(bool Ok, int StatusCode, string Error)> ActualizarAsync(int id, ClienteWriteDto dto, int? idUsuario)
    {
        var nombre = dto.Nombre.Trim();
        var cedula = dto.Cedula.Trim();
        var telefono = string.IsNullOrWhiteSpace(dto.Telefono) ? null : dto.Telefono.Trim();
        var correo = string.IsNullOrWhiteSpace(dto.Correo) ? null : dto.Correo.Trim();

        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();

        using var dupCmd = new SqlCommand("SELECT COUNT(1) FROM Clientes WHERE Cedula = @Cedula AND IdCliente <> @IdCliente", conn);
        dupCmd.Parameters.AddWithValue("@Cedula", cedula);
        dupCmd.Parameters.AddWithValue("@IdCliente", id);
        if (Convert.ToInt32(await dupCmd.ExecuteScalarAsync()) > 0)
        {
            return (false, StatusCodes.Status409Conflict, "Otro cliente ya utiliza esa cédula.");
        }

        var sql = @"
            UPDATE Clientes
            SET Nombre = @Nombre,
                Cedula = @Cedula,
                Telefono = @Telefono,
                Correo = @Correo
            WHERE IdCliente = @IdCliente";

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@IdCliente", id);
        cmd.Parameters.AddWithValue("@Nombre", nombre);
        cmd.Parameters.AddWithValue("@Cedula", cedula);
        cmd.Parameters.AddWithValue("@Telefono", (object?)telefono ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Correo", (object?)correo ?? DBNull.Value);

        var filas = await cmd.ExecuteNonQueryAsync();
        if (filas == 0)
        {
            return (false, StatusCodes.Status404NotFound, "No se encontró el cliente solicitado.");
        }

        await _bitacora.RegistrarAsync(idUsuario, "ACTUALIZAR", "Clientes", $"Actualizó al cliente '{nombre}' (ID {id})", conn);

        return (true, StatusCodes.Status204NoContent, string.Empty);
    }

    public async Task<(bool Ok, int StatusCode, string Error)> EliminarAsync(int id, int? idUsuario)
    {
        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();

        using var cmd = new SqlCommand("DELETE FROM Clientes WHERE IdCliente = @IdCliente", conn);
        cmd.Parameters.AddWithValue("@IdCliente", id);

        try
        {
            var filas = await cmd.ExecuteNonQueryAsync();
            if (filas == 0)
            {
                return (false, StatusCodes.Status404NotFound, "No se encontró el cliente solicitado.");
            }

            await _bitacora.RegistrarAsync(idUsuario, "ELIMINAR", "Clientes", $"Eliminó al cliente con ID {id}", conn);
            return (true, StatusCodes.Status204NoContent, string.Empty);
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            return (false, StatusCodes.Status409Conflict, "No se puede eliminar el cliente porque tiene reservas o adopciones asociadas.");
        }
    }
}