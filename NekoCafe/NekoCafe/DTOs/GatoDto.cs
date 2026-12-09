using System;
using System.Collections.Generic;
using System.Text;

namespace NekoCafe.DTOs
{
    public class GatoDto
    {
        public int IdGato { get; set; }
        public string Nombre { get; set; }
        public int IdRaza { get; set; }
        public string Raza { get; set; }
        public int EdadMeses { get; set; }
        public string Estado { get; set; }
        public string Temperamento { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public DateTime FechaIngreso { get; set; }
        public string Sexo { get; set; }
        public string ImagenRuta { get; set; }
    }
}
