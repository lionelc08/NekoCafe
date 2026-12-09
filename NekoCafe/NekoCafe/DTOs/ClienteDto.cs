using System;
using System.Collections.Generic;
using System.Text;

namespace NekoCafe.DTOs
{
    public class ClienteDto
    {
        public int IdCliente { get; set; }
        public string NombreCompleto { get; set; }
        public string Cedula { get; set; }
        public string Correo { get; set; }
        public string Telefono { get; set; }
    }
}
