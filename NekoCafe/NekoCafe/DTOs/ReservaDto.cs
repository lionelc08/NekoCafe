using System;
using System.Text.Json.Serialization;

namespace NekoCafe.DTOs
{
    public class ReservaDto
    {
        public int IdReserva { get; set; }
        public int IdCliente { get; set; }

        [JsonPropertyName("clienteNombre")]
        public string NombreCliente { get; set; } = "";

        [JsonPropertyName("fecha")]
        public DateTime FechaReserva { get; set; }

        public string Hora { get; set; } = "15:00:00";

        [JsonPropertyName("cantidadPersonas")]
        public int Personas { get; set; }

        public string Estado { get; set; } = "Pendiente";
    }
}