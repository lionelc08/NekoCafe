using NekoCafe.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace NekoCafe.Servicios
{
    public class UsuarioApi
    {
        public Task<List<UsuarioDto>> ListarAsync()
            => ApiClient.GetAsync<List<UsuarioDto>>("usuarios");

    public Task<UsuarioDto> CrearAsync(UsuarioDto dto)
        => ApiClient.PostAsync<UsuarioDto, UsuarioDto>("usuarios", dto);

    public Task ActualizarAsync(int idUsuario, UsuarioDto dto)
        => ApiClient.PutAsync($"usuarios/{idUsuario}", dto);

        public Task EliminarAsync(int idUsuario)
            => ApiClient.DeleteAsync($"usuarios/{idUsuario}");
}
}
