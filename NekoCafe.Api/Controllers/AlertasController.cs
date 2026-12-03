using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NekoCafeAPI.Models;
using NekoCafeAPI.Services;

namespace NekoCafeAPI.Controllers;

[ApiController]
[Route("api/alertas")]
[Authorize(Roles = "Admin,Empleado")]
public class AlertasController : ControllerBase
{
    private readonly AlertaService _alertaService;

    public AlertasController(AlertaService alertaService)
    {
        _alertaService = alertaService;
    }

    [HttpGet]
    public async Task<ActionResult<AlertasResponseDto>> GetAlertas()
    {
        var alertas = await _alertaService.ObtenerAlertasAsync();
        return Ok(alertas);
    }
}