using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NekoCafeAPI.Services;

namespace NekoCafeAPI.Controllers;

[ApiController]
[Route("api/reportes")]
[Authorize(Roles = "Admin,Empleado")]
public class ReportesController : ControllerBase
{
    private readonly ReporteService _reporteService;

    public ReportesController(ReporteService reporteService)
    {
        _reporteService = reporteService;
    }

    [HttpGet("{nombre}")]
    public async Task<IActionResult> ObtenerReporte(
        string nombre,
        [FromQuery] string? formato,
        [FromQuery] DateTime? desde,
        [FromQuery] DateTime? hasta,
        [FromQuery] string? estado,
        [FromQuery] int? idRaza,
        [FromQuery] string? proveedor)
    {
        if (!string.IsNullOrWhiteSpace(formato) && !string.Equals(formato.Trim(), "csv", StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest(new { message = "Por ahora solo se soporta el formato 'csv'." });
        }

        var (ok, statusCode, error, bytes, fileName) = await _reporteService.GenerarCsvAsync(
            nombre, desde, hasta, estado, idRaza, proveedor);

        if (!ok || bytes == null)
        {
            return StatusCode(statusCode, new { message = error });
        }

        return File(bytes, "text/csv; charset=utf-8", fileName);
    }
}