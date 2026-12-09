using System;
using System.Collections.Generic;
using System.Text;

namespace NekoCafe.DTOs
{
    public class AlertaDto
    {
        public int IdAlerta { get; set; }
        public string Tipo { get; set; }
        public string Mensaje { get; set; }
        public DateTime Fecha { get; set; }
        public bool Leida { get; set; }
    }
}
