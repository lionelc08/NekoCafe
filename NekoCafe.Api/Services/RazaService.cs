using Microsoft.Data.SqlClient;
using NekoCafeAPI.Data;
using NekoCafeAPI.Models;

namespace NekoCafeAPI.Services;

public class RazaService
{
    private readonly DbConnectionFactory _db;
    private readonly BitacoraService _bitacora;

    public RazaService(DbConnectionFactory db, BitacoraService bitacora)
    {
        _db = db;
        _bitacora = bitacora;
    }

    public async Task<List<RazaResponseDto>> ListarAsync()
    {
        var lista = new List<RazaResponseDto>();

        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();

        using var cmd = new SqlCommand(
            "SELECT IdRaza, Nombre, ImagenRuta FROM Razas ORDER BY Nombre",
            conn);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            lista.Add(new RazaResponseDto
            {
                IdRaza = reader.GetInt32(0),
                Nombre = reader.GetString(1),
                ImagenRuta = reader.IsDBNull(2) ? null : reader.GetString(2)
            });
        }

        return lista;
    }

    public async Task<RazaResponseDto?> ObtenerPorIdAsync(int id)
    {
        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();

        using var cmd = new SqlCommand(
            "SELECT IdRaza, Nombre, ImagenRuta FROM Razas WHERE IdRaza = @IdRaza",
            conn);
        cmd.Parameters.AddWithValue("@IdRaza", id);

        await using var reader = await cmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
        {
            return null;
        }

        return new RazaResponseDto
        {
            IdRaza = reader.GetInt32(0),
            Nombre = reader.GetString(1),
            ImagenRuta = reader.IsDBNull(2) ? null : reader.GetString(2)
        };
    }

    public async Task<(bool Ok, int StatusCode, string Error, RazaResponseDto? Creada)> CrearAsync(RazaCreateDto dto, int? idUsuario)
    {
        var nombre = dto.Nombre.Trim();
        var imagen = string.IsNullOrWhiteSpace(dto.ImagenRuta) ? null : dto.ImagenRuta.Trim();

        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();

        using var checkCmd = new SqlCommand("SELECT COUNT(1) FROM Razas WHERE Nombre = @Nombre", conn);
        checkCmd.Parameters.AddWithValue("@Nombre", nombre);
        var existe = Convert.ToInt32(await checkCmd.ExecuteScalarAsync()) > 0;
        if (existe)
        {
            return (false, StatusCodes.Status409Conflict, "Ya existe una raza con ese nombre.", null);
        }

        using var cmd = new SqlCommand(
            @"INSERT INTO Razas (Nombre, ImagenRuta)
              OUTPUT INSERTED.IdRaza
              VALUES (@Nombre, @ImagenRuta)",
            conn);
        cmd.Parameters.AddWithValue("@Nombre", nombre);
        cmd.Parameters.AddWithValue("@ImagenRuta", (object?)imagen ?? DBNull.Value);

        var nuevoId = Convert.ToInt32(await cmd.ExecuteScalarAsync());

        await _bitacora.RegistrarAsync(idUsuario, "CREAR", "Razas", $"Creó la raza '{nombre}' (ID {nuevoId})", conn);

        return (true, StatusCodes.Status201Created, string.Empty, new RazaResponseDto
        {
            IdRaza = nuevoId,
            Nombre = nombre,
            ImagenRuta = imagen
        });
    }
}