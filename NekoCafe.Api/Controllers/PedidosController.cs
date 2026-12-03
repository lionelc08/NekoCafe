using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NekoCafeAPI.Models;
using NekoCafeAPI.Services;

namespace NekoCafeAPI.Controllers;

[ApiController]
[Route("api/pedidos")]
[Authorize(Roles = "Admin,Empleado")]
public class PedidosController : ControllerBase
{
    private readonly PedidoService _pedidoService;

    public PedidosController(PedidoService pedidoService)
    {
        _pedidoService = pedidoService;
    }

    [HttpGet]
    public async Task<ActionResult<List<PedidoResponseDto>>> GetAll([FromQuery] string? estado, [FromQuery] string? proveedor)
    {
        var lista = await _pedidoService.ListarAsync(estado, proveedor);
        return Ok(lista);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PedidoResponseDto>> GetById(int id)
    {
        var pedido = await _pedidoService.ObtenerPorIdAsync(id);
        if (pedido == null)
        {
            return NotFound(new { message = "Pedido no encontrado." });
        }

        return Ok(pedido);
    }

    [HttpPost]
    public async Task<ActionResult<PedidoResponseDto>> Create([FromBody] PedidoCreateDto dto)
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

        var (ok, statusCode, error, creado) = await _pedidoService.CrearAsync(dto, idUsuario.Value);
        if (!ok || creado == null)
        {
            return StatusCode(statusCode, new { message = error });
        }

        return CreatedAtAction(nameof(GetById), new { id = creado.IdPedido }, creado);
    }

    [HttpPost("{id:int}/recibir")]
    public async Task<IActionResult> Recibir(int id)
    {
        var idUsuario = ObtenerIdUsuario();
        if (idUsuario == null)
        {
            return Unauthorized(new { message = "Token inválido sin identificador de usuario." });
        }

        var (ok, statusCode, error) = await _pedidoService.RecibirAsync(id, idUsuario.Value);
        if (!ok)
        {
            return StatusCode(statusCode, new { message = error });
        }

        return NoContent();
    }

    [HttpPost("{id:int}/cancelar")]
    public async Task<IActionResult> Cancelar(int id)
    {
        var idUsuario = ObtenerIdUsuario();
        if (idUsuario == null)
        {
            return Unauthorized(new { message = "Token inválido sin identificador de usuario." });
        }

        var (ok, statusCode, error) = await _pedidoService.CancelarAsync(id, idUsuario.Value);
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