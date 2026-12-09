using System;
using System.Collections.Generic;
using System.Text;

namespace NekoCafe.DTOs
{
    public class MatchAdopcionDto
    {
        public int IdGato { get; set; }
        public string NombreGato { get; set; }
        public string Raza { get; set; }
        public int PorcentajeCompatibilidad { get; set; }
        public string Motivo { get; set; }
    }
}
