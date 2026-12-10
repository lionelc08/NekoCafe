using NekoCafe.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;


namespace NekoCafe.Servicios
{
    public class AlertaApi
    {
        public Task<AlertasResponseDto> ObtenerAsync()
            => ApiClient.GetAsync<AlertasResponseDto>("alertas");

        public async Task<List<AlertaDto>> ListarActivasAsync()
        {
            var r = await ObtenerAsync();
            return r?.Items ?? new List<AlertaDto>();
        }

        public async Task<int> ObtenerConteoAsync()
        {
            var r = await ObtenerAsync();
            return r?.Items?.Count ?? 0;
        }
    }
}