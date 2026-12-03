using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NekoCafeAPI.Models;
using NekoCafeAPI.Services;

namespace NekoCafeAPI.Controllers;

[ApiController]
[Route("api/adopciones")]
[Authorize(Roles = "Admin,Empleado")]
public class AdopcionesController : ControllerBase
{
    private readonly AdopcionService _adopcionService;

    public AdopcionesController(AdopcionService adopcionService)
    {
        _adopcionService = adopcionService;
    }

    [HttpGet]
    public async Task<ActionResult<List<AdopcionResponseDto>>> GetAll()
    {
        var lista = await _adopcionService.ListarAsync();
        return Ok(lista);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AdopcionResponseDto>> GetById(int id)
    {
        var adopcion = await _adopcionService.ObtenerPorIdAsync(id);
        if (adopcion == null)
        {
            return NotFound(new { message = "Adopción no encontrada." });
        }

        return Ok(adopcion);
    }

    [HttpPost]
    public async Task<ActionResult<AdopcionResponseDto>> Create([FromBody] AdopcionCreateDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var idUsuario = ObtenerIdUsuario();
        if (idUsuario == null)
        {
            return Unauthorized(new { message = "Token inválido sin identificador de usuario." });
        }

        var (ok, statusCode, error, creada) = await _adopcionService.RegistrarAsync(dto, idUsuario.Value);
        if (!ok || creada == null)
        {
            return StatusCode(statusCode, new { message = error });
        }

        return CreatedAtAction(nameof(GetById), new { id = creada.IdAdopcion }, creada);
    }

    [HttpPost("{id:int}/anular")]
    public async Task<IActionResult> Anular(int id)
    {
        var idUsuario = ObtenerIdUsuario();
        if (idUsuario == null)
        {
            return Unauthorized(new { message = "Token inválido sin identificador de usuario." });
        }

        var (ok, statusCode, error) = await _adopcionService.AnularAsync(id, idUsuario.Value);
        if (!ok)
        {
            return StatusCode(statusCode, new { message = error });
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var idUsuario = ObtenerIdUsuario();
        if (idUsuario == null)
        {
            return Unauthorized(new { message = "Token inválido sin identificador de usuario." });
        }

        var (ok, statusCode, error) = await _adopcionService.AnularAsync(id, idUsuario.Value);
        if (!ok)
        {
            return StatusCode(statusCode, new { message = error });
        }

        return NoContent();
    }

    private int? ObtenerIdUsuario()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(claim, out var id) ? id : null;
    }
}