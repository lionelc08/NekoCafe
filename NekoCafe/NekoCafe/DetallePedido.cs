using System;
using System.Text.Json.Serialization;

namespace NekoCafe
{
    public class DetallePedido
    {
        public int IdPedido { get; set; }
        public int IdProducto { get; set; }

        [JsonPropertyName("productoNombre")]
        public string NombreProducto { get; set; } = "";

        public int Cantidad { get; set; }
        public decimal CostoUnitario { get; set; }
        public decimal Subtotal => Cantidad * CostoUnitario;
    }
}