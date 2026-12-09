using NekoCafe.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace NekoCafe.Servicios
{
    public class ProductoApi
    {
        public Task<List<ProductoDto>> ListarAsync(string filtro = "")
        {
            string url = string.IsNullOrWhiteSpace(filtro)
                ? "productos"
                : $"productos?buscar={Uri.EscapeDataString(filtro)}";
            return ApiClient.GetAsync<List<ProductoDto>>(url);
        }

        public Task<ProductoDto> CrearAsync(ProductoDto dto)
            => ApiClient.PostAsync<ProductoDto, ProductoDto>("productos", dto);

        public Task ActualizarAsync(int idProducto, ProductoDto dto)
            => ApiClient.PutAsync($"productos/{idProducto}", dto);

        public Task EliminarAsync(int idProducto)
            => ApiClient.DeleteAsync($"productos/{idProducto}");
    }
}
