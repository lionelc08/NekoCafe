using NekoCafe.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace NekoCafe.Servicios
{
    public class AlertaApi
    {
        public Task<List<AlertaDto>> ListarActivasAsync()
            => ApiClient.GetAsync<List<AlertaDto>>("alertas");

        public async Task<int> ObtenerConteoAsync()
        {
            var lista = await ListarActivasAsync();
            return lista?.Count ?? 0;
        }

        public Task MarcarLeidaAsync(int idAlerta)
            => ApiClient.PutAsync($"alertas/{idAlerta}/leer", new { });
    }
}
