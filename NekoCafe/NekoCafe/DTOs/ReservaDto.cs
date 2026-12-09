using System;
using System.Collections.Generic;
using System.Text;

namespace NekoCafe.DTOs
{
    public class ReservaDto
    {
        public int IdReserva { get; set; }
        public int IdCliente { get; set; }
        public string NombreCliente { get; set; }
        public DateTime FechaReserva { get; set; }
        public int Personas { get; set; }
        public string Estado { get; set; }
    }
}
