using System.Text.Json.Serialization;

namespace NekoCafe.DTOs
{
    public class LoginResponseDto
    {
        public string Token { get; set; } = "";
        public int IdUsuario { get; set; }
        public string NombreUsuario { get; set; } = "";

        [JsonPropertyName("nombre")]
        public string NombreCompleto { get; set; } = "";

        public string Rol { get; set; } = "";
    }
}