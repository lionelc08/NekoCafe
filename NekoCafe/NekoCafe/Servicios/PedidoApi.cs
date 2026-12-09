using NekoCafe.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace NekoCafe.Servicios
{
    public class PedidoApi
    {
        public Task<List<PedidoDto>> ListarAsync()
            => ApiClient.GetAsync<List<PedidoDto>>("pedidos");

        public Task<PedidoDto> CrearAsync(PedidoDto dto)
            => ApiClient.PostAsync<PedidoDto, PedidoDto>("pedidos", dto);

        public Task RecibirAsync(int idPedido)
            => ApiClient.PutAsync($"pedidos/{idPedido}/recibir", new { });

        public Task CancelarAsync(int idPedido)
            => ApiClient.PutAsync($"pedidos/{idPedido}/cancelar", new { });
    }
}
