using System;
using System.Collections.Generic;
using System.Text;

namespace NekoCafe.DTOs
{
    public class AdopcionDto
    {
        public int IdAdopcion { get; set; }
        public int IdGato { get; set; }
        public string NombreGato { get; set; }
        public int IdCliente { get; set; }
        public string NombreCliente { get; set; }
        public DateTime FechaAdopcion { get; set; }
        public string Estado { get; set; }
    }
}
