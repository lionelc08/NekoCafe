using System;

namespace NekoCafe
{
    public class Adopcion
    {
        public int IdAdopcion { get; set; }
        public int IdGato { get; set; }       // Llave foránea
        public int IdCliente { get; set; }    // Llave foránea
        public int IdUsuario { get; set; }    // Empleado que registra
        public DateTime Fecha { get; set; }
        public string Observaciones { get; set; }
    }
}
