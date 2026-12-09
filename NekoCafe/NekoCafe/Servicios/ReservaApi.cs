using NekoCafe.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace NekoCafe.Servicios
{
    public class ReservaApi
    {
        public Task<List<ReservaDto>> ListarAsync(string filtro = "")
        {
            string url = string.IsNullOrWhiteSpace(filtro)
                ? "reservas"
                : $"reservas?buscar={Uri.EscapeDataString(filtro)}";
            return ApiClient.GetAsync<List<ReservaDto>>(url);
        }

        public Task<ReservaDto> CrearAsync(ReservaDto dto)
            => ApiClient.PostAsync<ReservaDto, ReservaDto>("reservas", dto);

        public Task ActualizarAsync(int idReserva, ReservaDto dto)
            => ApiClient.PutAsync($"reservas/{idReserva}", dto);

        public Task EliminarAsync(int idReserva)
            => ApiClient.DeleteAsync($"reservas/{idReserva}");
    }
}
