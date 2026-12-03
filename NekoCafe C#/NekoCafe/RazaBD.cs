using System;
using System.Data;
using System.Data.SqlClient;

namespace NekoCafe
{
    public class RazaBD : ConexionBD
    {
        // READ — Listar todas las razas para llenar el ComboBox
        public DataTable Listar()
        {
            cmd.Parameters.Clear();
            cmd.CommandText = "SELECT IdRaza, Nombre, ImagenRuta FROM Razas ORDER BY Nombre ASC";

            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(ds);

            return ds.Tables[0];
        }

        // CREATE — Insertar una nueva raza con su imagen obligatoria
        public bool Insertar(Raza r)
        {
            cmd.Parameters.Clear();
            cmd.CommandText = "INSERT INTO Razas (Nombre, ImagenRuta) VALUES (@nom, @img)";

            cmd.Parameters.AddWithValue("@nom", r.Nombre);
            cmd.Parameters.AddWithValue("@img", r.ImagenRuta);

            try
            {
                con.Open();
                int filas = cmd.ExecuteNonQuery();
                return filas > 0;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }
    }
}