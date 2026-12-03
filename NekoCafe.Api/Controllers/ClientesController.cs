using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NekoCafeAPI.Models;
using NekoCafeAPI.Services;

namespace NekoCafeAPI.Controllers;

[ApiController]
[Route("api/clientes")]
[Authorize(Roles = "Admin,Empleado")]
public class ClientesController : ControllerBase
{
    private readonly ClienteService _clienteService;

    public ClientesController(ClienteService clienteService)
    {
        _clienteService = clienteService;
    }

    [HttpGet]
    public async Task<ActionResult<List<ClienteResponseDto>>> GetAll([FromQuery] string? buscar)
    {
        var lista = await _clienteService.ListarAsync(buscar);
        return Ok(lista);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClienteResponseDto>> GetById(int id)
    {
        var cliente = await _clienteService.ObtenerPorIdAsync(id);
        if (cliente == null)
        {
            return NotFound(new { message = "Cliente no encontrado." });
        }

        return Ok(cliente);
    }

    [HttpPost]
    public async Task<ActionResult<ClienteResponseDto>> Create([FromBody] ClienteWriteDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var idUsuario = ObtenerIdUsuario();
        var (ok, statusCode, error, creado) = await _clienteService.CrearAsync(dto, idUsuario);
        if (!ok || creado == null)
        {
            return StatusCode(statusCode, new { message = error });
        }

        return CreatedAtAction(nameof(GetById), new { id = creado.IdCliente }, creado);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] ClienteWriteDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var idUsuario = ObtenerIdUsuario();
        var (ok, statusCode, error) = await _clienteService.ActualizarAsync(id, dto, idUsuario);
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
        var (ok, statusCode, error) = await _clienteService.EliminarAsync(id, idUsuario);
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