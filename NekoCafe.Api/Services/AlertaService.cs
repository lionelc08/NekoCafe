using Microsoft.Data.SqlClient;
using NekoCafeAPI.Data;
using NekoCafeAPI.Models;

namespace NekoCafeAPI.Services;

public class AlertaService
{
    private readonly DbConnectionFactory _db;

    public AlertaService(DbConnectionFactory db)
    {
        _db = db;
    }

    public async Task<AlertasResponseDto> ObtenerAlertasAsync()
    {
        var respuesta = new AlertasResponseDto();
        var hoy = DateTime.Today;
        var limitePedidoDias = hoy.AddDays(-3);
        var limiteGatoAnio = hoy.AddYears(-1);

        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();

        using (var cmd = new SqlCommand(
            "SELECT IdProducto, Nombre, Stock FROM Productos WHERE Stock < @StockLimite ORDER BY Stock ASC",
            conn))
        {
            cmd.Parameters.AddWithValue("@StockLimite", 10);
            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var idProd = reader.GetInt32(0);
                var nombre = reader.GetString(1);
                var stock = reader.GetInt32(2);
                respuesta.StockBajo++;
                respuesta.Items.Add(new AlertaItemDto
                {
                    Tipo = "STOCK_BAJO",
                    Severidad = stock == 0 ? "Alta" : "Media",
                    Mensaje = $"Producto '{nombre}' con stock bajo ({stock} unidades).",
                    ReferenciaId = idProd
                });
            }
        }

        using (var cmd = new SqlCommand(
            @"SELECT r.IdReserva, c.Nombre, r.Hora, r.CantidadPersonas, r.Estado
              FROM Reservas r
              INNER JOIN Clientes c ON c.IdCliente = r.IdCliente
              WHERE r.Fecha = @Hoy AND r.Estado IN ('Pendiente', 'Confirmada')
              ORDER BY r.Hora ASC",
            conn))
        {
            cmd.Parameters.AddWithValue("@Hoy", hoy);
            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var idRes = reader.GetInt32(0);
                var cliente = reader.GetString(1);
                var hora = reader.GetTimeSpan(2).ToString(@"hh\:mm");
                var personas = reader.GetInt32(3);
                respuesta.ReservasHoy++;
                respuesta.Items.Add(new AlertaItemDto
                {
                    Tipo = "RESERVA_HOY",
                    Severidad = "Media",
                    Mensaje = $"Reserva hoy a las {hora} para {cliente} ({personas} personas).",
                    ReferenciaId = idRes
                });
            }
        }

        using (var cmd = new SqlCommand(
            @"SELECT IdPedido, Proveedor, FechaPedido, DATEDIFF(day, FechaPedido, @Hoy) AS DiasPendiente
              FROM PedidosRestock
              WHERE Estado = 'Pendiente' AND FechaPedido <= @LimiteFecha
              ORDER BY FechaPedido ASC",
            conn))
        {
            cmd.Parameters.AddWithValue("@Hoy", hoy);
            cmd.Parameters.AddWithValue("@LimiteFecha", limitePedidoDias);
            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var idPed = reader.GetInt32(0);
                var proveedor = reader.GetString(1);
                var dias = reader.GetInt32(3);
                respuesta.PedidosDemorados++;
                respuesta.Items.Add(new AlertaItemDto
                {
                    Tipo = "PEDIDO_DEMORADO",
                    Severidad = "Alta",
                    Mensaje = $"Pedido #{idPed} a '{proveedor}' pendiente hace {dias} días.",
                    ReferenciaId = idPed
                });
            }
        }

        using (var cmd = new SqlCommand(
            @"SELECT g.IdGato, g.Nombre, r.Nombre AS Raza, g.FechaIngreso
              FROM Gatos g
              INNER JOIN Razas r ON r.IdRaza = g.IdRaza
              WHERE g.Estado = 'Disponible' AND g.FechaIngreso <= @LimiteIngreso
              ORDER BY g.FechaIngreso ASC",
            conn))
        {
            cmd.Parameters.AddWithValue("@LimiteIngreso", limiteGatoAnio);
            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var idGato = reader.GetInt32(0);
                var nombre = reader.GetString(1);
                var raza = reader.GetString(2);
                var ingreso = reader.GetDateTime(3);
                respuesta.GatosLargaEstadia++;
                respuesta.Items.Add(new AlertaItemDto
                {
                    Tipo = "GATO_DISPONIBLE_LARGO",
                    Severidad = "Baja",
                    Mensaje = $"Gato '{nombre}' ({raza}) disponible desde {ingreso:yyyy-MM-dd}.",
                    ReferenciaId = idGato
                });
            }
        }

        respuesta.Total = respuesta.Items.Count;
        return respuesta;
    }
}