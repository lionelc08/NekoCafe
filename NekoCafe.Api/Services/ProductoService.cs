using Microsoft.Data.SqlClient;
using NekoCafeAPI.Data;
using NekoCafeAPI.Models;

namespace NekoCafeAPI.Services;

public class ProductoService
{
    private readonly DbConnectionFactory _db;
    private readonly BitacoraService _bitacora;

    public ProductoService(DbConnectionFactory db, BitacoraService bitacora)
    {
        _db = db;
        _bitacora = bitacora;
    }

    public async Task<List<ProductoResponseDto>> ListarAsync(string? buscar, string? categoria)
    {
        var lista = new List<ProductoResponseDto>();

        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();

        var sql = @"
            SELECT IdProducto, Nombre, Categoria, Precio, Stock
            FROM Productos
            WHERE (@Buscar IS NULL OR Nombre LIKE @Buscar)
              AND (@Categoria IS NULL OR Categoria = @Categoria)
            ORDER BY Nombre";

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Buscar", string.IsNullOrWhiteSpace(buscar) ? DBNull.Value : $"%{buscar.Trim()}%");
        cmd.Parameters.AddWithValue("@Categoria", string.IsNullOrWhiteSpace(categoria) ? DBNull.Value : categoria.Trim());

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            lista.Add(new ProductoResponseDto
            {
                IdProducto = reader.GetInt32(0),
                Nombre = reader.GetString(1),
                Categoria = reader.GetString(2),
                Precio = reader.GetDecimal(3),
                Stock = reader.GetInt32(4)
            });
        }

        return lista;
    }

    public async Task<ProductoResponseDto?> ObtenerPorIdAsync(int id)
    {
        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();

        using var cmd = new SqlCommand(
            "SELECT IdProducto, Nombre, Categoria, Precio, Stock FROM Productos WHERE IdProducto = @IdProducto",
            conn);
        cmd.Parameters.AddWithValue("@IdProducto", id);

        await using var reader = await cmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
        {
            return null;
        }

        return new ProductoResponseDto
        {
            IdProducto = reader.GetInt32(0),
            Nombre = reader.GetString(1),
            Categoria = reader.GetString(2),
            Precio = reader.GetDecimal(3),
            Stock = reader.GetInt32(4)
        };
    }

    public async Task<(bool Ok, int StatusCode, string Error, ProductoResponseDto? Creado)> CrearAsync(ProductoWriteDto dto, int? idUsuario)
    {
        var nombre = dto.Nombre.Trim();
        var categoria = dto.Categoria.Trim();

        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();

        var sql = @"
            INSERT INTO Productos (Nombre, Categoria, Precio, Stock)
            OUTPUT INSERTED.IdProducto
            VALUES (@Nombre, @Categoria, @Precio, @Stock)";

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Nombre", nombre);
        cmd.Parameters.AddWithValue("@Categoria", categoria);
        cmd.Parameters.AddWithValue("@Precio", Math.Round(dto.Precio, 2));
        cmd.Parameters.AddWithValue("@Stock", dto.Stock);

        var nuevoId = Convert.ToInt32(await cmd.ExecuteScalarAsync());

        await _bitacora.RegistrarAsync(idUsuario, "CREAR", "Productos", $"Creó producto '{nombre}' (ID {nuevoId}, Stock: {dto.Stock})", conn);

        return (true, StatusCodes.Status201Created, string.Empty, new ProductoResponseDto
        {
            IdProducto = nuevoId,
            Nombre = nombre,
            Categoria = categoria,
            Precio = Math.Round(dto.Precio, 2),
            Stock = dto.Stock
        });
    }

    public async Task<(bool Ok, int StatusCode, string Error)> ActualizarAsync(int id, ProductoWriteDto dto, int? idUsuario)
    {
        var nombre = dto.Nombre.Trim();
        var categoria = dto.Categoria.Trim();

        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();

        var sql = @"
            UPDATE Productos
            SET Nombre = @Nombre,
                Categoria = @Categoria,
                Precio = @Precio,
                Stock = @Stock
            WHERE IdProducto = @IdProducto";

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@IdProducto", id);
        cmd.Parameters.AddWithValue("@Nombre", nombre);
        cmd.Parameters.AddWithValue("@Categoria", categoria);
        cmd.Parameters.AddWithValue("@Precio", Math.Round(dto.Precio, 2));
        cmd.Parameters.AddWithValue("@Stock", dto.Stock);

        var filas = await cmd.ExecuteNonQueryAsync();
        if (filas == 0)
        {
            return (false, StatusCodes.Status404NotFound, "No se encontró el producto solicitado.");
        }

        await _bitacora.RegistrarAsync(idUsuario, "ACTUALIZAR", "Productos", $"Actualizó producto '{nombre}' (ID {id}, Stock: {dto.Stock})", conn);

        return (true, StatusCodes.Status204NoContent, string.Empty);
    }

    public async Task<(bool Ok, int StatusCode, string Error)> EliminarAsync(int id, int? idUsuario)
    {
        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();

        using var cmd = new SqlCommand("DELETE FROM Productos WHERE IdProducto = @IdProducto", conn);
        cmd.Parameters.AddWithValue("@IdProducto", id);

        try
        {
            var filas = await cmd.ExecuteNonQueryAsync();
            if (filas == 0)
            {
                return (false, StatusCodes.Status404NotFound, "No se encontró el producto solicitado.");
            }

            await _bitacora.RegistrarAsync(idUsuario, "ELIMINAR", "Productos", $"Eliminó producto ID {id}", conn);
            return (true, StatusCodes.Status204NoContent, string.Empty);
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            return (false, StatusCodes.Status409Conflict, "No se puede eliminar el producto porque está incluido en pedidos de restock.");
        }
    }
}