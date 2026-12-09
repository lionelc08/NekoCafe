using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using NekoCafe.DTOs;

namespace NekoCafe.Servicios
{
    public class AdopcionApi
    {
        public Task<List<AdopcionDto>> ListarAsync(string filtro = "")
        {
            string url = string.IsNullOrWhiteSpace(filtro) ? "adopciones" : $"adopciones?buscar={filtro}";
            return ApiClient.GetAsync<List<AdopcionDto>>(url);
        }

        public Task<AdopcionDto> RegistrarAsync(CrearAdopcionDto dto)
            => ApiClient.PostAsync<CrearAdopcionDto, AdopcionDto>("adopciones", dto);

        public Task AnularAsync(int idAdopcion)
            => ApiClient.DeleteAsync($"adopciones/{idAdopcion}");
    }
}