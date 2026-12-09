using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.SqlClient;
using NekoCafeAPI.Data;
using NekoCafeAPI.Models;

namespace NekoCafeAPI.Services;

public class UsuarioService
{
    private readonly DbConnectionFactory _db;
    private readonly BitacoraService _bitacora;

    public UsuarioService(DbConnectionFactory db, BitacoraService bitacora)
    {
        _db = db;
        _bitacora = bitacora;
    }

    public async Task<List<UsuarioResponseDto>> ListarAsync()
    {
        var lista = new List<UsuarioResponseDto>();

        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();

        using var cmd = new SqlCommand(
            "SELECT IdUsuario, NombreUsuario, NombreCompleto, Rol, Activo FROM Usuarios ORDER BY IdUsuario ASC",
            conn);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            lista.Add(new UsuarioResponseDto
            {
                IdUsuario = reader.GetInt32(0),
                NombreUsuario = reader.GetString(1),
                NombreCompleto = reader.GetString(2),
                Rol = reader.GetString(3),
                Activo = reader.GetBoolean(4)
            });
        }

        return lista;
    }

    public async Task<UsuarioResponseDto?> ObtenerPorIdAsync(int id)
    {
        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();

        using var cmd = new SqlCommand(
            "SELECT IdUsuario, NombreUsuario, NombreCompleto, Rol, Activo FROM Usuarios WHERE IdUsuario = @IdUsuario",
            conn);
        cmd.Parameters.AddWithValue("@IdUsuario", id);

        await using var reader = await cmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
        {
            return null;
        }

        return new UsuarioResponseDto
        {
            IdUsuario = reader.GetInt32(0),
            NombreUsuario = reader.GetString(1),
            NombreCompleto = reader.GetString(2),
            Rol = reader.GetString(3),
            Activo = reader.GetBoolean(4)
        };
    }

    public async Task<(bool Ok, int StatusCode, string Error, UsuarioResponseDto? Creado)> CrearAsync(UsuarioCreateDto dto, int idAdmin)
    {
        var nombreUsuario = dto.NombreUsuario.Trim();
        var nombreCompleto = dto.NombreCompleto.Trim();
        var rol = dto.Rol.Trim();
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(dto.Password));

        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();

        using var checkCmd = new SqlCommand("SELECT COUNT(1) FROM Usuarios WHERE NombreUsuario = @NombreUsuario", conn);
        checkCmd.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);
        if (Convert.ToInt32(await checkCmd.ExecuteScalarAsync()) > 0)
        {
            return (false, StatusCodes.Status409Conflict, "Ya existe un usuario con ese nombre de usuario.", null);
        }

        var sql = @"
            INSERT INTO Usuarios (NombreUsuario, PasswordHash, NombreCompleto, Rol, Activo)
            OUTPUT INSERTED.IdUsuario
            VALUES (@NombreUsuario, @PasswordHash, @NombreCompleto, @Rol, @Activo)";

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);
        cmd.Parameters.AddWithValue("@PasswordHash", hash);
        cmd.Parameters.AddWithValue("@NombreCompleto", nombreCompleto);
        cmd.Parameters.AddWithValue("@Rol", rol);
        cmd.Parameters.AddWithValue("@Activo", dto.Activo);

        var nuevoId = Convert.ToInt32(await cmd.ExecuteScalarAsync());

        await _bitacora.RegistrarAsync(idAdmin, "CREAR", "Usuarios", $"Creó usuario '{nombreUsuario}' (ID {nuevoId}, Rol: {rol})", conn);

        return (true, StatusCodes.Status201Created, string.Empty, new UsuarioResponseDto
        {
            IdUsuario = nuevoId,
            NombreUsuario = nombreUsuario,
            NombreCompleto = nombreCompleto,
            Rol = rol,
            Activo = dto.Activo
        });
    }

    public async Task<(bool Ok, int StatusCode, string Error)> ActualizarAsync(int id, UsuarioUpdateDto dto, int idAdmin)
    {
        var nombreUsuario = dto.NombreUsuario.Trim();
        var nombreCompleto = dto.NombreCompleto.Trim();
        var rol = dto.Rol.Trim();

        // Un admin no puede desactivarse ni quitarse el rol a sí mismo (el sistema podría quedar sin administradores).
        if (id == idAdmin && (!dto.Activo || !string.Equals(rol, "Admin", StringComparison.OrdinalIgnoreCase)))
        {
            return (false, StatusCodes.Status409Conflict, "No puede quitarse el rol de Admin ni desactivar su propio usuario.");
        }

        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();

        using var dupCmd = new SqlCommand(
            "SELECT COUNT(1) FROM Usuarios WHERE NombreUsuario = @NombreUsuario AND IdUsuario <> @IdUsuario",
            conn);
        dupCmd.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);
        dupCmd.Parameters.AddWithValue("@IdUsuario", id);
        if (Convert.ToInt32(await dupCmd.ExecuteScalarAsync()) > 0)
        {
            return (false, StatusCodes.Status409Conflict, "Otro usuario ya utiliza ese nombre de usuario.");
        }

        var actualizarClave = !string.IsNullOrWhiteSpace(dto.Password);
        var hash = actualizarClave ? SHA256.HashData(Encoding.UTF8.GetBytes(dto.Password!)) : null;

        var sql = actualizarClave
            ? @"UPDATE Usuarios
                SET NombreUsuario = @NombreUsuario,
                    PasswordHash = @PasswordHash,
                    NombreCompleto = @NombreCompleto,
                    Rol = @Rol,
                    Activo = @Activo
                WHERE IdUsuario = @IdUsuario"
            : @"UPDATE Usuarios
                SET NombreUsuario = @NombreUsuario,
                    NombreCompleto = @NombreCompleto,
                    Rol = @Rol,
                    Activo = @Activo
                WHERE IdUsuario = @IdUsuario";

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@IdUsuario", id);
        cmd.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);
        cmd.Parameters.AddWithValue("@NombreCompleto", nombreCompleto);
        cmd.Parameters.AddWithValue("@Rol", rol);
        cmd.Parameters.AddWithValue("@Activo", dto.Activo);
        if (actualizarClave)
        {
            cmd.Parameters.AddWithValue("@PasswordHash", hash!);
        }

        var filas = await cmd.ExecuteNonQueryAsync();
        if (filas == 0)
        {
            return (false, StatusCodes.Status404NotFound, "No se encontró el usuario solicitado.");
        }

        await _bitacora.RegistrarAsync(idAdmin, "ACTUALIZAR", "Usuarios", $"Actualizó usuario '{nombreUsuario}' (ID {id}, Rol: {rol})", conn);

        return (true, StatusCodes.Status204NoContent, string.Empty);
    }

    public async Task<(bool Ok, int StatusCode, string Error)> EliminarAsync(int id, int idAdmin)
    {
        if (id == idAdmin)
        {
            return (false, StatusCodes.Status409Conflict, "No puede eliminar su propio usuario activo.");
        }

        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();

        using var cmd = new SqlCommand("DELETE FROM Usuarios WHERE IdUsuario = @IdUsuario", conn);
        cmd.Parameters.AddWithValue("@IdUsuario", id);

        try
        {
            var filas = await cmd.ExecuteNonQueryAsync();
            if (filas == 0)
            {
                return (false, StatusCodes.Status404NotFound, "No se encontró el usuario solicitado.");
            }

            await _bitacora.RegistrarAsync(idAdmin, "ELIMINAR", "Usuarios", $"Eliminó usuario ID {id}", conn);
            return (true, StatusCodes.Status204NoContent, string.Empty);
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            return (false, StatusCodes.Status409Conflict, "No se puede eliminar el usuario porque tiene adopciones, pedidos o registros de bitácora asociados.");
        }
    }
}