using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NekoCafeAPI.Models;
using NekoCafeAPI.Services;

namespace NekoCafeAPI.Controllers;

[ApiController]
[Route("api/reservas")]
[Authorize(Roles = "Admin,Empleado")]
public class ReservasController : ControllerBase
{
    private readonly ReservaService _reservaService;

    public ReservasController(ReservaService reservaService)
    {
        _reservaService = reservaService;
    }

    [HttpGet]
    public async Task<ActionResult<List<ReservaResponseDto>>> GetAll([FromQuery] DateTime? fecha, [FromQuery] string? estado)
    {
        var lista = await _reservaService.ListarAsync(fecha, estado);
        return Ok(lista);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ReservaResponseDto>> GetById(int id)
    {
        var reserva = await _reservaService.ObtenerPorIdAsync(id);
        if (reserva == null)
        {
            return NotFound(new { message = "Reserva no encontrada." });
        }

        return Ok(reserva);
    }

    [HttpPost]
    public async Task<ActionResult<ReservaResponseDto>> Create([FromBody] ReservaWriteDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var idUsuario = ObtenerIdUsuario();
        var (ok, statusCode, error, creada) = await _reservaService.CrearAsync(dto, idUsuario);
        if (!ok || creada == null)
        {
            return StatusCode(statusCode, new { message = error });
        }

        return CreatedAtAction(nameof(GetById), new { id = creada.IdReserva }, creada);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] ReservaWriteDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var idUsuario = ObtenerIdUsuario();
        var (ok, statusCode, error) = await _reservaService.ActualizarAsync(id, dto, idUsuario);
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
        var (ok, statusCode, error) = await _reservaService.EliminarAsync(id, idUsuario);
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