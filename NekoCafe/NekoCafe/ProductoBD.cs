using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace NekoCafe
{
    public class ProductoBD : ConexionBD
    {
        public List<Producto> Listar()
        {
            var lista = new List<Producto>();
            string sql = "SELECT IdProducto, Nombre, Categoria, Precio, Stock FROM Productos ORDER BY Nombre";
            try
            {
                cmd.CommandText = sql;
                cmd.Parameters.Clear();
                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Producto
                        {
                            IdProducto = (int)dr["IdProducto"],
                            Nombre = dr["Nombre"].ToString(),
                            Categoria = dr["Categoria"].ToString(),
                            Precio = (decimal)dr["Precio"],
                            Stock = (int)dr["Stock"]
                        });
                    }
                }
            }
            catch (SqlException ex) { throw new Exception("Error al listar productos: " + ex.Message); }
            finally { if (con.State == ConnectionState.Open) con.Close(); }
            return lista;
        }

        public List<Producto> Buscar(string texto)
        {
            var lista = new List<Producto>();
            string sql = "SELECT IdProducto, Nombre, Categoria, Precio, Stock FROM Productos WHERE Nombre LIKE @p ORDER BY Nombre";
            try
            {
                cmd.CommandText = sql;
                cmd.Parameters.Clear();
                cmd.Parameters.Add("@p", SqlDbType.VarChar, 80).Value = "%" + texto + "%";
                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Producto
                        {
                            IdProducto = (int)dr["IdProducto"],
                            Nombre = dr["Nombre"].ToString(),
                            Categoria = dr["Categoria"].ToString(),
                            Precio = (decimal)dr["Precio"],
                            Stock = (int)dr["Stock"]
                        });
                    }
                }
            }
            catch (SqlException ex) { throw new Exception("Error al buscar productos: " + ex.Message); }
            finally { if (con.State == ConnectionState.Open) con.Close(); }
            return lista;
        }

        public void Insertar(Producto p)
        {
            string sql = "INSERT INTO Productos (Nombre, Categoria, Precio, Stock) VALUES (@n, @c, @pr, @s)";
            try
            {
                cmd.CommandText = sql;
                cmd.Parameters.Clear();
                cmd.Parameters.Add("@n", SqlDbType.VarChar, 80).Value = p.Nombre;
                cmd.Parameters.Add("@c", SqlDbType.VarChar, 30).Value = p.Categoria;
                var paramPrecio = cmd.Parameters.Add("@pr", SqlDbType.Decimal);
                paramPrecio.Precision = 8;
                paramPrecio.Scale = 2;
                paramPrecio.Value = p.Precio;
                cmd.Parameters.Add("@s", SqlDbType.Int).Value = p.Stock;
                con.Open();
                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex) { throw new Exception("Error al insertar producto: " + ex.Message); }
            finally { if (con.State == ConnectionState.Open) con.Close(); }
        }

        public void Actualizar(Producto p)
        {
            string sql = "UPDATE Productos SET Nombre=@n, Categoria=@c, Precio=@pr, Stock=@s WHERE IdProducto=@id";
            try
            {
                cmd.CommandText = sql;
                cmd.Parameters.Clear();
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = p.IdProducto;
                cmd.Parameters.Add("@n", SqlDbType.VarChar, 80).Value = p.Nombre;
                cmd.Parameters.Add("@c", SqlDbType.VarChar, 30).Value = p.Categoria;
                var paramPrecio = cmd.Parameters.Add("@pr", SqlDbType.Decimal);
                paramPrecio.Precision = 8;
                paramPrecio.Scale = 2;
                paramPrecio.Value = p.Precio;
                cmd.Parameters.Add("@s", SqlDbType.Int).Value = p.Stock;
                con.Open();
                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex) { throw new Exception("Error al actualizar producto: " + ex.Message); }
            finally { if (con.State == ConnectionState.Open) con.Close(); }
        }

        public void Eliminar(int idProducto)
        {
            string sql = "DELETE FROM Productos WHERE IdProducto=@id";
            try
            {
                cmd.CommandText = sql;
                cmd.Parameters.Clear();
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = idProducto;
                con.Open();
                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547) throw new Exception("No se puede eliminar: el producto tiene pedidos relacionados.");
                throw new Exception("Error al eliminar producto: " + ex.Message);
            }
            finally { if (con.State == ConnectionState.Open) con.Close(); }
        }
    }
}