using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace NekoCafe
{
    public class PedidoBD : ConexionBD
    {
        public List<Pedido> Listar()
        {
            var lista = new List<Pedido>();
            string sql = @"
                SELECT p.IdPedido, p.IdUsuario, p.Proveedor, p.FechaPedido, p.FechaEntrega, p.Estado,
                       ISNULL((SELECT SUM(Cantidad * CostoUnitario) FROM DetallePedido d WHERE d.IdPedido = p.IdPedido), 0) AS Total
                FROM PedidosRestock p ORDER BY p.FechaPedido DESC";
            try
            {
                cmd.CommandText = sql;
                cmd.Parameters.Clear();
                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Pedido
                        {
                            IdPedido = (int)dr["IdPedido"],
                            IdUsuario = (int)dr["IdUsuario"],
                            Proveedor = dr["Proveedor"].ToString(),
                            FechaPedido = (DateTime)dr["FechaPedido"],
                            FechaEntrega = dr["FechaEntrega"] == DBNull.Value ? (DateTime?)null : (DateTime)dr["FechaEntrega"],
                            Estado = dr["Estado"].ToString(),
                            Total = (decimal)dr["Total"]
                        });
                    }
                }
            }
            catch (SqlException ex) { throw new Exception("Error al listar pedidos: " + ex.Message); }
            finally { if (con.State == ConnectionState.Open) con.Close(); }
            return lista;
        }

        public int Registrar(Pedido pedido, List<DetallePedido> detalles)
        {
            if (detalles == null || detalles.Count == 0) throw new Exception("El pedido no tiene items.");

            try
            {
                con.Open();
                using (var tx = con.BeginTransaction())
                {
                    try
                    {
                        string sqlPedido = @"
                            INSERT INTO PedidosRestock (IdUsuario, Proveedor, FechaPedido, FechaEntrega, Estado)
                            OUTPUT INSERTED.IdPedido
                            VALUES (@u, @pv, @fp, @fe, @e)";

                        cmd.CommandText = sqlPedido;
                        cmd.Parameters.Clear();
                        cmd.Transaction = tx;

                        cmd.Parameters.Add("@u", SqlDbType.Int).Value = pedido.IdUsuario;
                        cmd.Parameters.Add("@pv", SqlDbType.VarChar, 100).Value = pedido.Proveedor;
                        cmd.Parameters.Add("@fp", SqlDbType.Date).Value = pedido.FechaPedido.Date;
                        cmd.Parameters.Add("@fe", SqlDbType.Date).Value = DBNull.Value;
                        cmd.Parameters.Add("@e", SqlDbType.VarChar, 15).Value = "Pendiente";

                        int idPedido = (int)cmd.ExecuteScalar();

                        string sqlDet = "INSERT INTO DetallePedido (IdPedido, IdProducto, Cantidad, CostoUnitario) VALUES (@idp, @idprod, @cant, @costo)";
                        foreach (var d in detalles)
                        {
                            cmd.CommandText = sqlDet;
                            cmd.Parameters.Clear();
                            cmd.Parameters.Add("@idp", SqlDbType.Int).Value = idPedido;
                            cmd.Parameters.Add("@idprod", SqlDbType.Int).Value = d.IdProducto;
                            cmd.Parameters.Add("@cant", SqlDbType.Int).Value = d.Cantidad;
                            var paramCosto = cmd.Parameters.Add("@costo", SqlDbType.Decimal);
                            paramCosto.Precision = 8;
                            paramCosto.Scale = 2;
                            paramCosto.Value = d.CostoUnitario;
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                        return idPedido;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al registrar pedido: " + ex.Message);
            }
            finally { if (con.State == ConnectionState.Open) con.Close(); }
        }

        public void Recibir(int idPedido)
        {
            try
            {
                con.Open();
                using (var tx = con.BeginTransaction())
                {
                    try
                    {
                        cmd.CommandText = "SELECT Estado FROM PedidosRestock WHERE IdPedido=@id";
                        cmd.Parameters.Clear();
                        cmd.Transaction = tx;
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = idPedido;

                        var estadoObj = cmd.ExecuteScalar();
                        if (estadoObj == null) throw new Exception("El pedido no existe.");
                        if (estadoObj.ToString() != "Pendiente") throw new Exception("Solo se pueden recibir pedidos Pendientes.");

                        var items = new List<(int, int)>();
                        cmd.CommandText = "SELECT IdProducto, Cantidad FROM DetallePedido WHERE IdPedido=@id";
                        cmd.Parameters.Clear();
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = idPedido;
                        using (var dr = cmd.ExecuteReader())
                        {
                            while (dr.Read()) items.Add(((int)dr["IdProducto"], (int)dr["Cantidad"]));
                        }

                        foreach (var (idProd, cant) in items)
                        {
                            cmd.CommandText = "UPDATE Productos SET Stock = Stock + @cant WHERE IdProducto = @idprod";
                            cmd.Parameters.Clear();
                            cmd.Parameters.Add("@idprod", SqlDbType.Int).Value = idProd;
                            cmd.Parameters.Add("@cant", SqlDbType.Int).Value = cant;
                            if (cmd.ExecuteNonQuery() != 1) throw new Exception("Error al actualizar stock.");
                        }

                        cmd.CommandText = "UPDATE PedidosRestock SET Estado='Recibido', FechaEntrega=CAST(GETDATE() AS DATE) WHERE IdPedido=@id";
                        cmd.Parameters.Clear();
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = idPedido;
                        cmd.ExecuteNonQuery();

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al recibir pedido: " + ex.Message);
            }
            finally { if (con.State == ConnectionState.Open) con.Close(); }
        }

        public void Cancelar(int idPedido)
        {
            try
            {
                cmd.CommandText = "UPDATE PedidosRestock SET Estado='Cancelado' WHERE IdPedido=@id AND Estado='Pendiente'";
                cmd.Parameters.Clear();
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = idPedido;
                con.Open();
                if (cmd.ExecuteNonQuery() != 1) throw new Exception("Solo se pueden cancelar pedidos Pendientes.");
            }
            catch (SqlException ex) { throw new Exception("Error al cancelar pedido: " + ex.Message); }
            finally { if (con.State == ConnectionState.Open) con.Close(); }
        }
    }
}