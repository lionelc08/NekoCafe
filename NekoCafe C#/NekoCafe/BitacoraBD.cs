using NekoCafe;
using System;
using System.Data;
using System.Data.SqlClient;

// ---------- Sesion: quien esta usando el sistema ahora mismo ----------
public static class Sesion
{
    public static Usuario UsuarioActual { get; private set; }

    public static int IdUsuario
    {
        get { return UsuarioActual == null ? 0 : UsuarioActual.IdUsuario; }
    }

    public static bool EsAdmin
    {
        get { return UsuarioActual != null && UsuarioActual.Rol == "Admin"; }
    }

    public static void Iniciar(Usuario u) { UsuarioActual = u; }
    public static void Cerrar() { UsuarioActual = null; }
}

// ---------- Bitacora: quien hizo que y cuando ----------
public class BitacoraBD : ConexionBD
{
    // Uso desde cualquier formulario:
    //   new BitacoraBD().Registrar("ELIMINAR", "Gatos", "Se elimino el gato Luna");
    // Si no hay sesion (login fallido) se guarda NULL en IdUsuario.
    public bool Registrar(string accion, string modulo, string detalle)
    {
        cmd.Parameters.Clear();
        cmd.CommandText = "INSERT INTO Bitacora (IdUsuario, Accion, Modulo, Detalle) " +
                          "VALUES (@idu, @accion, @modulo, @detalle)";
        cmd.Parameters.Add("@idu", SqlDbType.Int).Value =
            Sesion.IdUsuario > 0 ? (object)Sesion.IdUsuario : DBNull.Value;
        cmd.Parameters.AddWithValue("@accion", accion);
        cmd.Parameters.AddWithValue("@modulo", modulo);
        cmd.Parameters.AddWithValue("@detalle", detalle);

        try
        {
            con.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
        catch (SqlException)
        {
            return false;   // un fallo en la bitacora no debe tumbar la operacion principal
        }
        finally
        {
            con.Close();
        }
    }

    // Para la pantalla de Bitacora: LEFT JOIN porque los intentos de login
    // fallidos tienen IdUsuario NULL y con INNER JOIN no aparecerian.
    public DataTable Listar()
    {
        cmd.Parameters.Clear();
        cmd.CommandText =
            "SELECT b.IdBitacora, b.FechaHora, " +
            "       ISNULL(u.NombreUsuario, '(sin sesión)') AS Usuario, " +
            "       b.Accion, b.Modulo, b.Detalle " +
            "FROM Bitacora b " +
            "LEFT JOIN Usuarios u ON b.IdUsuario = u.IdUsuario " +
            "ORDER BY b.IdBitacora DESC";
        DataSet ds = new DataSet();
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        da.Fill(ds);
        return ds.Tables[0];
    }

    public DataTable Filtrar(DateTime desde, DateTime hasta, string accion, string texto)
    {
        DataTable dt = new DataTable();
        using (SqlConnection con = ObtenerConexion())
        {
            string sql = @"SELECT b.IdBitacora AS Id,
                              b.FechaHora AS [Fecha y hora],
                              ISNULL(u.NombreUsuario, 'No autenticado') AS Usuario,
                              b.Accion AS [Acción],
                              b.Modulo AS [Módulo],
                              b.Detalle
                       FROM Bitacora b
                       LEFT JOIN Usuarios u ON b.IdUsuario = u.IdUsuario
                       WHERE b.FechaHora >= @Desde
                         AND b.FechaHora < @Hasta
                         AND (@Accion = 'Todas' OR b.Accion = @Accion)
                         AND (@Texto = '' OR b.Detalle LIKE @TextoLike OR ISNULL(u.NombreUsuario, '') LIKE @TextoLike)
                       ORDER BY b.FechaHora DESC";

            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@Desde", SqlDbType.DateTime).Value = desde.Date;
                cmd.Parameters.Add("@Hasta", SqlDbType.DateTime).Value = hasta.Date.AddDays(1);
                cmd.Parameters.Add("@Accion", SqlDbType.VarChar, 50).Value = accion;
                cmd.Parameters.Add("@Texto", SqlDbType.VarChar, 200).Value = texto;
                cmd.Parameters.Add("@TextoLike", SqlDbType.VarChar, 202).Value = "%" + texto + "%";

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
        }
        return dt;
    }
}
