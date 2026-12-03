using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NekoCafeAPI.Models;
using NekoCafeAPI.Services;

namespace NekoCafeAPI.Controllers;

[ApiController]
[Route("api/publico")]
[AllowAnonymous]
public class PublicoController : ControllerBase
{
    private readonly PublicoService _publicoService;

    public PublicoController(PublicoService publicoService)
    {
        _publicoService = publicoService;
    }

    [HttpGet("gatos")]
    public async Task<ActionResult<List<GatoResponseDto>>> GetGatosDisponibles([FromQuery] int? idRaza)
    {
        var lista = await _publicoService.ListarGatosDisponiblesAsync(idRaza);
        return Ok(lista);
    }

    [HttpGet("menu")]
    public async Task<ActionResult<List<ProductoResponseDto>>> GetMenu()
    {
        var menu = await _publicoService.ListarMenuAsync();
        return Ok(menu);
    }

    [HttpPost("reservas")]
    public async Task<ActionResult<ReservaPublicaResponseDto>> CrearReserva([FromBody] ReservaPublicaCreateDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var (ok, statusCode, error, creada) = await _publicoService.CrearReservaPublicaAsync(dto);
        if (!ok || creada == null)
        {
            return StatusCode(statusCode, new { message = error });
        }

        return CreatedAtAction(nameof(GetGatosDisponibles), null, creada);
    }

    [HttpPost("match")]
    public async Task<ActionResult<List<GatoMatchResponseDto>>> CalcularMatch([FromBody] MatchRequestDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var match = await _publicoService.CalcularMatchAsync(request);
        return Ok(match);
    }
}