using Microsoft.Data.SqlClient;
using NekoCafeAPI.Data;
using NekoCafeAPI.Models;

namespace NekoCafeAPI.Services;

public class BitacoraConsultaService
{
    private readonly DbConnectionFactory _db;

    public BitacoraConsultaService(DbConnectionFactory db)
    {
        _db = db;
    }

    public async Task<List<BitacoraResponseDto>> ListarAsync(string? modulo, string? accion, DateTime? desde, DateTime? hasta)
    {
        var lista = new List<BitacoraResponseDto>();

        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();

        var fechaHastaFin = hasta.HasValue ? hasta.Value.Date.AddDays(1).AddSeconds(-1) : (DateTime?)null;

        var sql = @"
            SELECT b.IdBitacora, b.IdUsuario,
                   ISNULL(u.NombreUsuario, 'Sistema') AS UsuarioNombre,
                   b.Accion, b.Modulo, b.Detalle, b.FechaHora
            FROM Bitacora b
            LEFT JOIN Usuarios u ON u.IdUsuario = b.IdUsuario
            WHERE (@Modulo IS NULL OR b.Modulo = @Modulo)
              AND (@Accion IS NULL OR b.Accion = @Accion)
              AND (@Desde IS NULL OR b.FechaHora >= @Desde)
              AND (@Hasta IS NULL OR b.FechaHora <= @Hasta)
            ORDER BY b.FechaHora DESC, b.IdBitacora DESC";

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Modulo", string.IsNullOrWhiteSpace(modulo) ? DBNull.Value : modulo.Trim());
        cmd.Parameters.AddWithValue("@Accion", string.IsNullOrWhiteSpace(accion) ? DBNull.Value : accion.Trim());
        cmd.Parameters.AddWithValue("@Desde", (object?)desde?.Date ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Hasta", (object?)fechaHastaFin ?? DBNull.Value);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            lista.Add(new BitacoraResponseDto
            {
                IdBitacora = reader.GetInt32(0),
                IdUsuario = reader.IsDBNull(1) ? null : reader.GetInt32(1),
                UsuarioNombre = reader.GetString(2),
                Accion = reader.GetString(3),
                Modulo = reader.IsDBNull(4) ? null : reader.GetString(4),
                Detalle = reader.IsDBNull(5) ? null : reader.GetString(5),
                FechaHora = reader.GetDateTime(6)
            });
        }

        return lista;
    }
}