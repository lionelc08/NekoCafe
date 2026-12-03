using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NekoCafeAPI.Models;
using NekoCafeAPI.Services;

namespace NekoCafeAPI.Controllers;

[ApiController]
[Route("api/gatos")]
[Authorize(Roles = "Admin,Empleado")]
public class GatosController : ControllerBase
{
    private readonly GatoService _gatoService;

    public GatosController(GatoService gatoService)
    {
        _gatoService = gatoService;
    }

    [HttpGet]
    public async Task<ActionResult<List<GatoResponseDto>>> GetAll(
        [FromQuery] string? nombre,
        [FromQuery] string? estado,
        [FromQuery] int? idRaza)
    {
        var lista = await _gatoService.ListarAsync(nombre, estado, idRaza);
        return Ok(lista);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<GatoResponseDto>> GetById(int id)
    {
        var gato = await _gatoService.ObtenerPorIdAsync(id);
        if (gato == null)
        {
            return NotFound(new { message = "Gato no encontrado." });
        }

        return Ok(gato);
    }

    [HttpPost]
    public async Task<ActionResult<GatoResponseDto>> Create([FromBody] GatoWriteDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var idUsuario = ObtenerIdUsuario();
        var (ok, statusCode, error, creado) = await _gatoService.CrearAsync(dto, idUsuario);
        if (!ok || creado == null)
        {
            return StatusCode(statusCode, new { message = error });
        }

        return CreatedAtAction(nameof(GetById), new { id = creado.IdGato }, creado);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] GatoWriteDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var idUsuario = ObtenerIdUsuario();
        var (ok, statusCode, error) = await _gatoService.ActualizarAsync(id, dto, idUsuario);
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
        var (ok, statusCode, error) = await _gatoService.EliminarAsync(id, idUsuario);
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