using NekoCafe;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

public class Usuario
{
    public int IdUsuario { get; set; }
    public string NombreUsuario { get; set; }
    public string Password { get; set; }  
    public string NombreCompleto { get; set; }
    public string Rol { get; set; }
    public bool Activo { get; set; }
}


public class UsuarioBD : ConexionBD
{

    public Usuario Login(string nombreUsuario, string password)
    {
        cmd.Parameters.Clear();
        cmd.CommandText = "SELECT IdUsuario, NombreUsuario, NombreCompleto, Rol " +
                          "FROM Usuarios " +
                          "WHERE NombreUsuario = @u " +
                          "AND PasswordHash = HASHBYTES('SHA2_256', @p) " +
                          "AND Activo = 1";
        cmd.Parameters.Add("@u", SqlDbType.VarChar, 30).Value = nombreUsuario;
        cmd.Parameters.Add("@p", SqlDbType.VarChar, 50).Value = password;

        try
        {
            con.Open();
            using (SqlDataReader dr = cmd.ExecuteReader())
            {
                if (dr.Read())
                {
                    Usuario u = new Usuario();
                    u.IdUsuario = dr.GetInt32(0);
                    u.NombreUsuario = dr.GetString(1);
                    u.NombreCompleto = dr.GetString(2);
                    u.Rol = dr.GetString(3);
                    u.Activo = true;
                    return u;
                }
            }
            return null;
        }
        finally
        {
            con.Close();   
        }
    }

    public List<Usuario> Listar()
    {
        var lista = new List<Usuario>();
        using (SqlConnection con = ObtenerConexion())
        {
            string sql = "SELECT IdUsuario, NombreUsuario, NombreCompleto, Rol, Activo FROM Usuarios ORDER BY IdUsuario DESC";
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Usuario
                        {
                            IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
                            NombreUsuario = dr["NombreUsuario"].ToString(),
                            NombreCompleto = dr["NombreCompleto"].ToString(),
                            Rol = dr["Rol"].ToString(),
                            Activo = Convert.ToBoolean(dr["Activo"])
                        });
                    }
                }
            }
        }
        return lista;
    }

    public List<Usuario> Buscar(string texto)
    {
        var lista = new List<Usuario>();
        using (SqlConnection con = ObtenerConexion())
        {
            string sql = @"SELECT IdUsuario, NombreUsuario, NombreCompleto, Rol, Activo
                       FROM Usuarios
                       WHERE NombreUsuario LIKE @texto OR NombreCompleto LIKE @texto
                       ORDER BY IdUsuario DESC";
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@texto", SqlDbType.VarChar, 100).Value = "%" + texto + "%";
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Usuario
                        {
                            IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
                            NombreUsuario = dr["NombreUsuario"].ToString(),
                            NombreCompleto = dr["NombreCompleto"].ToString(),
                            Rol = dr["Rol"].ToString(),
                            Activo = Convert.ToBoolean(dr["Activo"])
                        });
                    }
                }
            }
        }
        return lista;
    }

    public bool Insertar(Usuario u, string passwordPlano)
    {
        using (SqlConnection con = ObtenerConexion())
        {
            string sql = @"INSERT INTO Usuarios (NombreUsuario, NombreCompleto, PasswordHash, Rol, Activo)
                       VALUES (@NombreUsuario, @NombreCompleto, HASHBYTES('SHA2_256', @Password), @Rol, @Activo)";
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@NombreUsuario", SqlDbType.VarChar, 30).Value = u.NombreUsuario;
                cmd.Parameters.Add("@NombreCompleto", SqlDbType.VarChar, 100).Value = u.NombreCompleto;
                cmd.Parameters.Add("@Password", SqlDbType.VarChar, 50).Value = passwordPlano;
                cmd.Parameters.Add("@Rol", SqlDbType.VarChar, 20).Value = u.Rol;
                cmd.Parameters.Add("@Activo", SqlDbType.Bit).Value = u.Activo;
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }

    public bool Actualizar(Usuario u, string passwordPlano)
    {
        using (SqlConnection con = ObtenerConexion())
        {
            bool cambiarPass = !string.IsNullOrWhiteSpace(passwordPlano);
            string sql = cambiarPass
                ? @"UPDATE Usuarios SET NombreUsuario = @NombreUsuario, NombreCompleto = @NombreCompleto,
                PasswordHash = HASHBYTES('SHA2_256', @Password), Rol = @Rol, Activo = @Activo
                WHERE IdUsuario = @IdUsuario"
                : @"UPDATE Usuarios SET NombreUsuario = @NombreUsuario, NombreCompleto = @NombreCompleto,
                Rol = @Rol, Activo = @Activo
                WHERE IdUsuario = @IdUsuario";

            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = u.IdUsuario;
                cmd.Parameters.Add("@NombreUsuario", SqlDbType.VarChar, 30).Value = u.NombreUsuario;
                cmd.Parameters.Add("@NombreCompleto", SqlDbType.VarChar, 100).Value = u.NombreCompleto;
                cmd.Parameters.Add("@Rol", SqlDbType.VarChar, 20).Value = u.Rol;
                cmd.Parameters.Add("@Activo", SqlDbType.Bit).Value = u.Activo;
                if (cambiarPass)
                    cmd.Parameters.Add("@Password", SqlDbType.VarChar, 50).Value = passwordPlano;

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }

    public bool Desactivar(int idUsuario)
    {
        using (SqlConnection con = ObtenerConexion())
        {
            string sql = "UPDATE Usuarios SET Activo = 0 WHERE IdUsuario = @IdUsuario";
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario;
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }

    public bool Eliminar(int idUsuario)
    {
        using (SqlConnection con = ObtenerConexion())
        {
            string sql = "DELETE FROM Usuarios WHERE IdUsuario = @IdUsuario";
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario;
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }

}