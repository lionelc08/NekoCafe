using System;
using System.Data;
using System.Data.SqlClient;

namespace NekoCafe
{
    public class ClienteBD : ConexionBD
    {
        public DataTable Listar()
        {
            cmd.Parameters.Clear();
            cmd.CommandText = "SELECT IdCliente, Nombre, Cedula, Telefono, Correo FROM Clientes";

            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(ds);
            return ds.Tables[0];
        }

        public DataTable Buscar(string filtro)
        {
            cmd.Parameters.Clear();
            cmd.CommandText = "SELECT IdCliente, Nombre, Cedula, Telefono, Correo FROM Clientes " +
                              "WHERE Nombre LIKE @filtro OR Cedula LIKE @filtro";

            cmd.Parameters.AddWithValue("@filtro", "%" + filtro + "%");

            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(ds);
            return ds.Tables[0];
        }

        public bool Insertar(Cliente c)
        {
            try
            {
                cmd.Parameters.Clear();
                cmd.CommandText = "INSERT INTO Clientes (Nombre, Cedula, Telefono, Correo) " +
                                  "VALUES (@nom, @ced, @tel, @cor)";

                cmd.Parameters.AddWithValue("@nom", c.Nombre);
                cmd.Parameters.AddWithValue("@ced", c.Cedula);
                cmd.Parameters.AddWithValue("@tel", (object)c.Telefono ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@cor", (object)c.Correo ?? DBNull.Value);

                // Si por algún error pasado quedó abierta, la cerramos por seguridad
                if (con.State == ConnectionState.Open) con.Close();

                con.Open();
                int filas = cmd.ExecuteNonQuery();
                return filas > 0;
            }
            finally
            {
                // Este bloque finally GARANTIZA que la conexión siempre se cierre
                con.Close();
            }
        }

        public bool Actualizar(Cliente c)
        {
            try
            {
                cmd.Parameters.Clear();
                cmd.CommandText = "UPDATE Clientes SET Nombre = @nom, Cedula = @ced, " +
                                  "Telefono = @tel, Correo = @cor WHERE IdCliente = @id";

                cmd.Parameters.AddWithValue("@id", c.IdCliente);
                cmd.Parameters.AddWithValue("@nom", c.Nombre);
                cmd.Parameters.AddWithValue("@ced", c.Cedula);
                cmd.Parameters.AddWithValue("@tel", (object)c.Telefono ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@cor", (object)c.Correo ?? DBNull.Value);

                if (con.State == ConnectionState.Open) con.Close();
                con.Open();
                int filas = cmd.ExecuteNonQuery();
                return filas > 0;
            }
            finally
            {
                con.Close();
            }
        }

        public bool Eliminar(int idCliente)
        {
            try
            {
                cmd.Parameters.Clear();
                cmd.CommandText = "DELETE FROM Clientes WHERE IdCliente = @id";
                cmd.Parameters.AddWithValue("@id", idCliente);

                if (con.State == ConnectionState.Open) con.Close();
                con.Open();
                int filas = cmd.ExecuteNonQuery();
                return filas > 0;
            }
            finally
            {
                con.Close();
            }
        }
    }
}