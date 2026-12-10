using System;
using System.Text.Json.Serialization;

namespace NekoCafe.DTOs
{
    public class AdopcionDto
    {
        public int IdAdopcion { get; set; }
        public int IdGato { get; set; }

        [JsonPropertyName("gatoNombre")]
        public string NombreGato { get; set; } = "";

        public int IdCliente { get; set; }

        [JsonPropertyName("clienteNombre")]
        public string NombreCliente { get; set; } = "";

        [JsonPropertyName("fecha")]
        public DateTime FechaAdopcion { get; set; }

        [JsonPropertyName("estadoGato")]
        public string Estado { get; set; } = "";

        public string? Observaciones { get; set; }
    }
}