using System;
using System.Collections.Generic;
using System.Text;

namespace NekoCafe.DTOs
{
    public class PedidoDto
    {
        public int IdPedido { get; set; }
        public int IdUsuario { get; set; }
        public string Proveedor { get; set; }
        public DateTime FechaPedido { get; set; }
        public string Estado { get; set; }
        public decimal Total { get; set; }

        public List<DetallePedido> Detalles { get; set; } = new();
    }
}
