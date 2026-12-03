using System.ComponentModel.DataAnnotations;

namespace NekoCafeAPI.Models;

public class ClienteWriteDto
{
    [Required(ErrorMessage = "El nombre del cliente es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La cédula es obligatoria.")]
    [StringLength(20, ErrorMessage = "La cédula no puede superar 20 caracteres.")]
    public string Cedula { get; set; } = string.Empty;

    [StringLength(20, ErrorMessage = "El teléfono no puede superar 20 caracteres.")]
    public string? Telefono { get; set; }

    [StringLength(100, ErrorMessage = "El correo no puede superar 100 caracteres.")]
    [EmailAddress(ErrorMessage = "El formato del correo no es válido.")]
    public string? Correo { get; set; }
}

public class ClienteResponseDto
{
    public int IdCliente { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Cedula { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public string? Correo { get; set; }
}

public class ReservaWriteDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un cliente válido.")]
    public int IdCliente { get; set; }

    [Required(ErrorMessage = "La fecha de la reserva es obligatoria.")]
    public DateTime Fecha { get; set; }

    [Required(ErrorMessage = "La hora de la reserva es obligatoria.")]
    public string Hora { get; set; } = "15:00:00";

    [Range(1, 20, ErrorMessage = "La cantidad de personas debe estar entre 1 y 20.")]
    public int CantidadPersonas { get; set; }

    [Required(ErrorMessage = "El estado es obligatorio.")]
    [RegularExpression("^(Pendiente|Confirmada|Cancelada|Completada)$", ErrorMessage = "Estado de reserva no válido.")]
    public string Estado { get; set; } = "Pendiente";
}

public class ReservaResponseDto
{
    public int IdReserva { get; set; }
    public int IdCliente { get; set; }
    public string ClienteNombre { get; set; } = string.Empty;
    public string ClienteCedula { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public string Hora { get; set; } = string.Empty;
    public int CantidadPersonas { get; set; }
    public string Estado { get; set; } = string.Empty;
}