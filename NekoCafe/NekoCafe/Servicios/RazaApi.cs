using NekoCafe.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NekoCafe.Servicios
{
    public class RazaApi
    {
        public Task<List<RazaDto>> ListarAsync()
            => ApiClient.GetAsync<List<RazaDto>>("razas");

        public Task<RazaDto> CrearAsync(RazaDto dto)
            => ApiClient.PostAsync<RazaDto, RazaDto>("razas", dto);
    }
}