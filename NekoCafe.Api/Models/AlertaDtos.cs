namespace NekoCafeAPI.Models;

public class AlertaItemDto
{
    public string Tipo { get; set; } = string.Empty;
    public string Severidad { get; set; } = "Media";
    public string Mensaje { get; set; } = string.Empty;
    public int? ReferenciaId { get; set; }
}

public class AlertasResponseDto
{
    public int Total { get; set; }
    public int StockBajo { get; set; }
    public int ReservasHoy { get; set; }
    public int PedidosDemorados { get; set; }
    public int GatosLargaEstadia { get; set; }
    public List<AlertaItemDto> Items { get; set; } = new();
}