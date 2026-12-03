using System;
using System.Collections.Generic;
using System.Text;

namespace NekoCafe
{
    public class Gato
    {
        public int IdGato { get; set; }
        public string Nombre { get; set; }
        public int IdRaza { get; set; } // Llave Foránea
        public DateTime FechaNacimiento { get; set; }
        public string Sexo { get; set; }
        public string Estado { get; set; }
        public DateTime FechaIngreso { get; set; }
    }
}
