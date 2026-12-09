using NekoCafe.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace NekoCafe.Servicios
{
    public class GatoApi
    {
        public Task<List<GatoDto>> ListarAsync(string filtro = "")
        {
            string url = string.IsNullOrWhiteSpace(filtro)
                ? "gatos"
                : $"gatos?buscar={Uri.EscapeDataString(filtro)}";
            return ApiClient.GetAsync<List<GatoDto>>(url);
        }

        public Task<GatoDto> CrearAsync(GatoDto dto)
            => ApiClient.PostAsync<GatoDto, GatoDto>("gatos", dto);

        public Task ActualizarAsync(int idGato, GatoDto dto)
            => ApiClient.PutAsync($"gatos/{idGato}", dto);

        public Task EliminarAsync(int idGato)
            => ApiClient.DeleteAsync($"gatos/{idGato}");
    }
}
