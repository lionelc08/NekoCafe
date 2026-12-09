using NekoCafe.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace NekoCafe.Servicios
{
    public class ClienteApi
    {
        public Task<List<ClienteDto>> ListarAsync(string filtro = "")
        {
            string url = string.IsNullOrWhiteSpace(filtro)
                ? "clientes"
                : $"clientes?buscar={Uri.EscapeDataString(filtro)}";
            return ApiClient.GetAsync<List<ClienteDto>>(url);
        }

        public Task<ClienteDto> CrearAsync(ClienteDto dto)
            => ApiClient.PostAsync<ClienteDto, ClienteDto>("clientes", dto);

        public Task ActualizarAsync(int idCliente, ClienteDto dto)
            => ApiClient.PutAsync($"clientes/{idCliente}", dto);

        public Task EliminarAsync(int idCliente)
            => ApiClient.DeleteAsync($"clientes/{idCliente}");
    }
}
