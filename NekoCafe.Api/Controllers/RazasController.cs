using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NekoCafeAPI.Models;
using NekoCafeAPI.Services;

namespace NekoCafeAPI.Controllers;

[ApiController]
[Route("api/razas")]
[Authorize(Roles = "Admin,Empleado")]
public class RazasController : ControllerBase
{
    private readonly RazaService _razaService;

    public RazasController(RazaService razaService)
    {
        _razaService = razaService;
    }

    [HttpGet]
    public async Task<ActionResult<List<RazaResponseDto>>> GetAll()
    {
        var lista = await _razaService.ListarAsync();
        return Ok(lista);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RazaResponseDto>> GetById(int id)
    {
        var raza = await _razaService.ObtenerPorIdAsync(id);
        if (raza == null)
        {
            return NotFound(new { message = "Raza no encontrada." });
        }

        return Ok(raza);
    }

    [HttpPost]
    public async Task<ActionResult<RazaResponseDto>> Create([FromBody] RazaCreateDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var idUsuario = ObtenerIdUsuario();
        var (ok, statusCode, error, creada) = await _razaService.CrearAsync(dto, idUsuario);
        if (!ok || creada == null)
        {
            return StatusCode(statusCode, new { message = error });
        }

        return CreatedAtAction(nameof(GetById), new { id = creada.IdRaza }, creada);
    }

    private int? ObtenerIdUsuario()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(claim, out var id) ? id : null;
    }
}