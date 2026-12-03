using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NekoCafeAPI.Models;
using NekoCafeAPI.Services;

namespace NekoCafeAPI.Controllers;

[ApiController]
[Route("api/bitacora")]
[Authorize(Roles = "Admin")]
public class BitacoraController : ControllerBase
{
    private readonly BitacoraConsultaService _bitacoraService;

    public BitacoraController(BitacoraConsultaService bitacoraService)
    {
        _bitacoraService = bitacoraService;
    }

    [HttpGet]
    public async Task<ActionResult<List<BitacoraResponseDto>>> GetAll(
        [FromQuery] string? modulo,
        [FromQuery] string? accion,
        [FromQuery] DateTime? desde,
        [FromQuery] DateTime? hasta)
    {
        var lista = await _bitacoraService.ListarAsync(modulo, accion, desde, hasta);
        return Ok(lista);
    }
}