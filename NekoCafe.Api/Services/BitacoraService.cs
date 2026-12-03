using Microsoft.Data.SqlClient;
using NekoCafeAPI.Data;

namespace NekoCafeAPI.Services;

public class BitacoraService
{
    private readonly DbConnectionFactory _db;

    public BitacoraService(DbConnectionFactory db)
    {
        _db = db;
    }

    public async Task RegistrarAsync(
        int? idUsuario,
        string accion,
        string modulo,
        string detalle,
        SqlConnection? conexionExistente = null,
        SqlTransaction? transaccionExistente = null)
    {
        var creaConexion = conexionExistente == null;
        var conexion = conexionExistente ?? _db.CreateConnection();

        if (creaConexion)
        {
            await conexion.OpenAsync();
        }

        try
        {
            using var cmd = new SqlCommand(
                @"INSERT INTO Bitacora (IdUsuario, Accion, Modulo, Detalle, FechaHora)
                  VALUES (@IdUsuario, @Accion, @Modulo, @Detalle, GETDATE())",
                conexion,
                transaccionExistente);

            cmd.Parameters.AddWithValue("@IdUsuario", (object?)idUsuario ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Accion", accion.Trim());
            cmd.Parameters.AddWithValue("@Modulo", modulo.Trim());
            cmd.Parameters.AddWithValue("@Detalle", (object?)detalle ?? DBNull.Value);

            await cmd.ExecuteNonQueryAsync();
        }
        finally
        {
            if (creaConexion)
            {
                await conexion.DisposeAsync();
            }
        }
    }
}