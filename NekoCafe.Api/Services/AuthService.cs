using Microsoft.Data.SqlClient;
using NekoCafeAPI.Data;
using NekoCafeAPI.Models;
using NekoCafeAPI.Services;
using System.Security.Cryptography;
using System.Text;

namespace NekoCafeAPI.Services;

public class AuthService
{
    private readonly DbConnectionFactory _db;
    private readonly JwtService _jwt;
    private readonly BitacoraService _bitacora;

    public AuthService(DbConnectionFactory db, JwtService jwt, BitacoraService bitacora)
    {
        _db = db;
        _jwt = jwt;
        _bitacora = bitacora;
    }

    public async Task<(bool Ok, int StatusCode, string Mensaje, LoginResponseDto? Datos)> LoginAsync(LoginRequestDto request)
    {
        var usuarioLimpio = request.Usuario.Trim();
        var hashIngresado = SHA256.HashData(Encoding.UTF8.GetBytes(request.Password));

        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();

        using var cmd = new SqlCommand(
            @"SELECT IdUsuario, NombreUsuario, PasswordHash, NombreCompleto, Rol, Activo
              FROM Usuarios
              WHERE NombreUsuario = @NombreUsuario",
            conn);
        cmd.Parameters.AddWithValue("@NombreUsuario", usuarioLimpio);

        int? idUsuario = null;
        string nombreUsuario = string.Empty;
        byte[]? hashBd = null;
        string nombreCompleto = string.Empty;
        string rol = string.Empty;
        bool activo = false;

        await using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            idUsuario = reader.GetInt32(0);
            nombreUsuario = reader.GetString(1);
            hashBd = (byte[])reader[2];
            nombreCompleto = reader.GetString(3);
            rol = reader.GetString(4);
            activo = reader.GetBoolean(5);
        }
        await reader.CloseAsync();

        if (idUsuario == null || hashBd == null || !activo || !CryptographicOperations.FixedTimeEquals(hashIngresado, hashBd))
        {
            await _bitacora.RegistrarAsync(
                idUsuario,
                "LOGIN_FALLIDO",
                "Auth",
                $"Intento fallido con usuario: {usuarioLimpio}",
                conn);

            return (false, StatusCodes.Status401Unauthorized, "Credenciales inválidas o usuario inactivo.", null);
        }

        await _bitacora.RegistrarAsync(
            idUsuario,
            "LOGIN",
            "Auth",
            $"Inicio de sesión de {nombreUsuario}",
            conn);

        var token = _jwt.GenerarToken(idUsuario.Value, nombreUsuario, nombreCompleto, rol);

        return (true, StatusCodes.Status200OK, "OK", new LoginResponseDto
        {
            Token = token,
            Nombre = nombreCompleto,
            Rol = rol
        });
    }
}