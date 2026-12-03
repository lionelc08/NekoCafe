using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Configuration;
using System.Text;

namespace NekoCafe
{
    public class ConexionBD
    {
        protected SqlConnection con;
        protected SqlCommand cmd;

        private readonly string cadenaConexion;

        public ConexionBD()
        {
            cadenaConexion = ConfigurationManager
                .ConnectionStrings["miBD"].ConnectionString;
            string cadena = cadenaConexion;
            con = new SqlConnection(cadena);
            cmd = new SqlCommand();
            cmd.Connection = con;
        }

        // Devuelve una conexión nueva e independiente (la usan BitacoraBD y UsuarioBD)
        protected SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadenaConexion);
        }
    }
}
