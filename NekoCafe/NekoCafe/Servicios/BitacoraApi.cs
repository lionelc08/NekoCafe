using NekoCafe.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace NekoCafe.Servicios
{
    public class BitacoraApi
    {
        public Task<List<BitacoraDto>> ListarAsync(DateTime? desde = null, DateTime? hasta = null)
        {
            string url = "bitacora";
            if (desde.HasValue && hasta.HasValue)
                url += $"?desde={desde.Value:yyyy-MM-dd}&hasta={hasta.Value:yyyy-MM-dd}";
            return ApiClient.GetAsync<List<BitacoraDto>>(url);
        }

        public Task RegistrarAsync(string accion, string modulo, string detalle)
            => ApiClient.PostAsync<BitacoraDto, BitacoraDto>("bitacora", new BitacoraDto
            {
                Usuario = Sesion.NombreUsuario,
                Accion = accion,
                Detalle = $"{modulo}: {detalle}",
                Fecha = DateTime.Now
            });
    }
}
