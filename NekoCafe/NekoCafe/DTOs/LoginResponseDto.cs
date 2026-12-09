using System;
using System.Collections.Generic;
using System.Text;

namespace NekoCafe.DTOs
{
    public class LoginResponseDto
    {
        public string Token { get; set; }
        public int IdUsuario { get; set; }
        public string NombreUsuario { get; set; }
        public string NombreCompleto { get; set; }
        public string Rol { get; set; }
    }
}
