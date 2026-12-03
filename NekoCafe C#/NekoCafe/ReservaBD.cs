using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NekoCafe
{
    public class ReservaBD : ConexionBD
    {
        // Listar con JOIN a Clientes (oculta IdCliente en pantalla si se desea, pero lo trae para CellClick)
        public DataTable Listar()
        {
            cmd.Parameters.Clear();
            cmd.CommandText = @"SELECT r.IdReserva, c.Nombre AS Cliente, r.Fecha, r.Hora, 
                                       r.CantidadPersonas AS Personas, r.Estado, r.IdCliente 
                                FROM Reservas r
                                INNER JOIN Clientes c ON c.IdCliente = r.IdCliente
                                ORDER BY r.Fecha DESC, r.Hora DESC";

            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(ds);
            return ds.Tables[0];
        }

        // Buscar por nombre de cliente y filtrar por estado
        public DataTable Buscar(string texto, string estadoFiltro)
        {
            cmd.Parameters.Clear();
            string sql = @"SELECT r.IdReserva, c.Nombre AS Cliente, r.Fecha, r.Hora, 
                                  r.CantidadPersonas AS Personas, r.Estado, r.IdCliente 
                           FROM Reservas r
                           INNER JOIN Clientes c ON c.IdCliente = r.IdCliente
                           WHERE c.Nombre LIKE @texto";

            if (!string.IsNullOrEmpty(estadoFiltro) && estadoFiltro != "Todos")
            {
                sql += " AND r.Estado = @estado";
            }

            sql += " ORDER BY r.Fecha DESC, r.Hora DESC";
            cmd.CommandText = sql;

            cmd.Parameters.AddWithValue("@texto", "%" + texto + "%");
            if (!string.IsNullOrEmpty(estadoFiltro) && estadoFiltro != "Todos")
            {
                cmd.Parameters.AddWithValue("@estado", estadoFiltro);
            }

            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(ds);
            return ds.Tables[0];
        }

        // CREATE — Insertar nueva reserva
        public bool Insertar(Reserva res)
        {
            try
            {
                cmd.Parameters.Clear();
                cmd.CommandText = @"INSERT INTO Reservas (IdCliente, Fecha, Hora, CantidadPersonas, Estado) 
                                    VALUES (@idCliente, @fecha, @hora, @cant, @estado)";

                cmd.Parameters.AddWithValue("@idCliente", res.IdCliente);
                cmd.Parameters.AddWithValue("@fecha", res.Fecha);
                cmd.Parameters.AddWithValue("@hora", res.Hora);
                cmd.Parameters.AddWithValue("@cant", res.CantidadPersonas);
                cmd.Parameters.AddWithValue("@estado", res.Estado);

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

        // UPDATE — Actualizar reserva existente
        public bool Actualizar(Reserva res)
        {
            try
            {
                cmd.Parameters.Clear();
                cmd.CommandText = @"UPDATE Reservas 
                                    SET IdCliente = @idCliente, Fecha = @fecha, Hora = @hora, 
                                        CantidadPersonas = @cant, Estado = @estado 
                                    WHERE IdReserva = @idReserva";

                cmd.Parameters.AddWithValue("@idReserva", res.IdReserva);
                cmd.Parameters.AddWithValue("@idCliente", res.IdCliente);
                cmd.Parameters.AddWithValue("@fecha", res.Fecha);
                cmd.Parameters.AddWithValue("@hora", res.Hora);
                cmd.Parameters.AddWithValue("@cant", res.CantidadPersonas);
                cmd.Parameters.AddWithValue("@estado", res.Estado);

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

        // DELETE — Eliminar reserva
        public bool Eliminar(int idReserva)
        {
            try
            {
                cmd.Parameters.Clear();
                cmd.CommandText = "DELETE FROM Reservas WHERE IdReserva = @idReserva";
                cmd.Parameters.AddWithValue("@idReserva", idReserva);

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