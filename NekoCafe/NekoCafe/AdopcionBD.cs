using System;
using System.Data;
using System.Data.SqlClient;

namespace NekoCafe
{
    public class AdopcionBD : ConexionBD
    {
        private const string SelectBase =
            "SELECT a.IdAdopcion, g.Nombre AS Gato, c.Nombre AS Cliente, " +
            "u.NombreCompleto AS Empleado, a.Fecha, a.Observaciones " +
            "FROM Adopciones a " +
            "INNER JOIN Gatos g ON g.IdGato = a.IdGato " +
            "INNER JOIN Clientes c ON c.IdCliente = a.IdCliente " +
            "INNER JOIN Usuarios u ON u.IdUsuario = a.IdUsuario ";

        // READ — Listar todas las adopciones
        public DataTable Listar()
        {
            cmd.Parameters.Clear();
            cmd.CommandText = SelectBase + "ORDER BY a.Fecha DESC, a.IdAdopcion DESC";

            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(ds);
            return ds.Tables[0];
        }

        // READ — Buscar por nombre de gato o de cliente
        public DataTable Buscar(string texto)
        {
            cmd.Parameters.Clear();
            cmd.CommandText = SelectBase +
                              "WHERE g.Nombre LIKE @texto OR c.Nombre LIKE @texto " +
                              "ORDER BY a.Fecha DESC, a.IdAdopcion DESC";
            cmd.Parameters.AddWithValue("@texto", "%" + texto + "%");

            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(ds);
            return ds.Tables[0];
        }

        // CREATE — Registra la adopción y marca el gato como 'Adoptado'.
        // Las dos operaciones van en una transacción: o se hacen ambas o ninguna.
        public bool Registrar(Adopcion a)
        {
            SqlTransaction tran = null;
            try
            {
                if (con.State == ConnectionState.Open) con.Close();
                con.Open();
                tran = con.BeginTransaction();
                cmd.Transaction = tran;

                // Solo se puede adoptar un gato que siga 'Disponible'
                cmd.Parameters.Clear();
                cmd.CommandText = "UPDATE Gatos SET Estado = 'Adoptado' " +
                                  "WHERE IdGato = @idGato AND Estado = 'Disponible'";
                cmd.Parameters.AddWithValue("@idGato", a.IdGato);
                if (cmd.ExecuteNonQuery() == 0)
                {
                    tran.Rollback();
                    return false;
                }

                cmd.Parameters.Clear();
                cmd.CommandText = "INSERT INTO Adopciones (IdGato, IdCliente, IdUsuario, Fecha, Observaciones) " +
                                  "VALUES (@idGato, @idCliente, @idUsuario, @fecha, @obs)";
                cmd.Parameters.AddWithValue("@idGato", a.IdGato);
                cmd.Parameters.AddWithValue("@idCliente", a.IdCliente);
                cmd.Parameters.AddWithValue("@idUsuario", a.IdUsuario);
                cmd.Parameters.AddWithValue("@fecha", a.Fecha);
                cmd.Parameters.AddWithValue("@obs",
                    string.IsNullOrWhiteSpace(a.Observaciones) ? (object)DBNull.Value : a.Observaciones);
                int filas = cmd.ExecuteNonQuery();

                tran.Commit();
                return filas > 0;
            }
            catch
            {
                if (tran != null && tran.Connection != null) tran.Rollback();
                throw;
            }
            finally
            {
                cmd.Transaction = null;
                con.Close();
            }
        }
    }
}
