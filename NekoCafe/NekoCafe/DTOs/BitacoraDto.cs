using System;
using System.Collections.Generic;
using System.Text;

namespace NekoCafe.DTOs
{
    public class BitacoraDto
    {
        public int IdBitacora { get; set; }
        public string Usuario { get; set; }
        public string Accion { get; set; }
        public string Detalle { get; set; }
        public DateTime Fecha { get; set; }
    }
}
