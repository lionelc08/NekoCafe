using System;
using System.Collections.Generic;
using System.Text;

namespace NekoCafe.DTOs
{
    public class CrearAdopcionDto
    {
        public int IdGato { get; set; }
        public int IdCliente { get; set; }
        public DateTime FechaAdopcion { get; set; }
    }
}
