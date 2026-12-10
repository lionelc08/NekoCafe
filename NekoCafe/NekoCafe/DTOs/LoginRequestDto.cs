using System;
using System.Collections.Generic;
using System.Text;

using System.Text.Json.Serialization;

namespace NekoCafe.DTOs
{
    public class LoginRequestDto
    {
        public string Usuario { get; set; } = "";

        [JsonPropertyName("Password")]
        public string Contrasena { get; set; } = ""; 
    }
}