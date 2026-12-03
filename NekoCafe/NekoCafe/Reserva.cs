using System;

namespace NekoCafe
{
    public class Reserva
    {
        public int IdReserva { get; set; }
        public int IdCliente { get; set; }    // Llave foránea
        public DateTime Fecha { get; set; }
        public TimeSpan Hora { get; set; }
        public int CantidadPersonas { get; set; }
        public string Estado { get; set; }    // Pendiente, Confirmada, Cancelada, Completada
    }
}
