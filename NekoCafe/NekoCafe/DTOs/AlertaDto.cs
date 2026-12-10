using System;
using System.Collections.Generic;
using System.Text;


namespace NekoCafe.DTOs
{
    public class AlertaDto
    {
        public string Tipo { get; set; } = "";
        public string Severidad { get; set; } = "";
        public string Mensaje { get; set; } = "";
        public int? ReferenciaId { get; set; }
    }

    public class AlertasResponseDto
    {
        public int Total { get; set; }
        public int StockBajo { get; set; }
        public int ReservasHoy { get; set; }
        public int PedidosDemorados { get; set; }
        public int GatosLargaEstadia { get; set; }
        public List<AlertaDto> Items { get; set; } = new();
    }
}