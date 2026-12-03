using System;
using System.Data;
using System.Data.SqlClient;

namespace NekoCafe
{
    public class GatoBD : ConexionBD
    {
        // CREATE — Insertar un gato
        public bool Insertar(Gato g)
        {
            cmd.Parameters.Clear();
            cmd.CommandText = "INSERT INTO Gatos (Nombre, IdRaza, FechaNacimiento, Sexo, Estado, FechaIngreso) " +
                              "VALUES (@nom, @idRaza, @fechaNac, @sexo, @estado, @fechaIng)";

            cmd.Parameters.AddWithValue("@nom", g.Nombre);
            cmd.Parameters.AddWithValue("@idRaza", g.IdRaza);
            cmd.Parameters.AddWithValue("@fechaNac", g.FechaNacimiento);
            cmd.Parameters.AddWithValue("@sexo", g.Sexo);
            cmd.Parameters.AddWithValue("@estado", g.Estado);
            cmd.Parameters.AddWithValue("@fechaIng", g.FechaIngreso);

            con.Open();
            int filas = cmd.ExecuteNonQuery();
            con.Close();

            return filas > 0;
        }

        // READ — Listar todos con JOIN a Razas (Para el DataGridView)
        public DataTable Listar()
        {
            cmd.Parameters.Clear();
            cmd.CommandText = "SELECT g.IdGato, g.Nombre, r.Nombre AS Raza, " +
                              "g.FechaNacimiento, g.Sexo, g.Estado, g.FechaIngreso, r.ImagenRuta " +
                              "FROM Gatos g INNER JOIN Razas r ON g.IdRaza = r.IdRaza";

            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(ds);

            return ds.Tables[0];
        }

        // READ — Buscar gatos por nombre y estado
        public DataTable Buscar(string nombre, string estado)
        {
            cmd.Parameters.Clear();
            string sql = "SELECT g.IdGato, g.Nombre, r.Nombre AS Raza, " +
                         "g.FechaNacimiento, g.Sexo, g.Estado, g.FechaIngreso, r.ImagenRuta " +
                         "FROM Gatos g INNER JOIN Razas r ON g.IdRaza = r.IdRaza " +
                         "WHERE g.Nombre LIKE @nom";

            if (estado != "Todos")
            {
                sql += " AND g.Estado = @est";
            }

            cmd.CommandText = sql;
            cmd.Parameters.AddWithValue("@nom", "%" + nombre + "%");

            if (estado != "Todos")
            {
                cmd.Parameters.AddWithValue("@est", estado);
            }

            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(ds);

            return ds.Tables[0];
        }

        // UPDATE — Actualizar un gato existente
        public bool Actualizar(Gato g)
        {
            cmd.Parameters.Clear();
            cmd.CommandText = "UPDATE Gatos SET Nombre=@nom, IdRaza=@idRaza, FechaNacimiento=@fechaNac, " +
                              "Sexo=@sexo, Estado=@estado, FechaIngreso=@fechaIng " +
                              "WHERE IdGato=@id";

            cmd.Parameters.AddWithValue("@nom", g.Nombre);
            cmd.Parameters.AddWithValue("@idRaza", g.IdRaza);
            cmd.Parameters.AddWithValue("@fechaNac", g.FechaNacimiento);
            cmd.Parameters.AddWithValue("@sexo", g.Sexo);
            cmd.Parameters.AddWithValue("@estado", g.Estado);
            cmd.Parameters.AddWithValue("@fechaIng", g.FechaIngreso);
            cmd.Parameters.AddWithValue("@id", g.IdGato);

            con.Open();
            int filas = cmd.ExecuteNonQuery();
            con.Close();

            return filas > 0;
        }

        // DELETE — Eliminar por Id
        public bool Eliminar(int idGato)
        {
            cmd.Parameters.Clear();
            cmd.CommandText = "DELETE FROM Gatos WHERE IdGato=@id";

            cmd.Parameters.AddWithValue("@id", idGato);

            con.Open();
            int filas = cmd.ExecuteNonQuery();
            con.Close();

            return filas > 0;
        }

        // Filtrar por ID de la Raza
        public DataTable FiltrarPorRaza(int idRaza)
        {
            cmd.Parameters.Clear();
            cmd.CommandText = "SELECT G.IdGato, G.Nombre, R.Nombre as Raza, G.FechaNacimiento, G.FechaIngreso, G.Estado, G.Sexo, R.ImagenRuta " +
                              "FROM Gatos G INNER JOIN Razas R ON G.IdRaza = R.IdRaza " +
                              "WHERE G.IdRaza = @idRaza";

            cmd.Parameters.AddWithValue("@idRaza", idRaza);

            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(ds);

            return ds.Tables[0];
        }

        // Filtrar por Nombre
        public DataTable FiltrarPorNombre(string nombreBuscado)
        {
            cmd.Parameters.Clear();
            cmd.CommandText = "SELECT G.IdGato, G.Nombre, R.Nombre as Raza, G.FechaNacimiento, G.FechaIngreso, G.Estado, G.Sexo, R.ImagenRuta " +
                              "FROM Gatos G INNER JOIN Razas R ON G.IdRaza = R.IdRaza " +
                              "WHERE G.Nombre LIKE @nombre";

            cmd.Parameters.AddWithValue("@nombre", "%" + nombreBuscado + "%");

            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(ds);

            return ds.Tables[0];
        }
    }
}