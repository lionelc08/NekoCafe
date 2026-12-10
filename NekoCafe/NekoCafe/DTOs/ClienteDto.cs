using System.Text.Json.Serialization;

namespace NekoCafe.DTOs
{
    public class ClienteDto
    {
        public int IdCliente { get; set; }

        [JsonPropertyName("nombre")] 
        public string NombreCompleto { get; set; } = "";

        public string Cedula { get; set; } = "";
        private string _correo = "";
        public string? Correo
        {
            get => _correo;
            set => _correo = value ?? "";
        }
        public string Telefono { get; set; } = "";
    }
}