using System.ComponentModel.DataAnnotations;

namespace NekoCafeAPI.Models;

public class ReservaPublicaCreateDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La cédula es obligatoria.")]
    [StringLength(20, ErrorMessage = "La cédula no puede superar 20 caracteres.")]
    public string Cedula { get; set; } = string.Empty;

    [StringLength(20, ErrorMessage = "El teléfono no puede superar 20 caracteres.")]
    public string? Telefono { get; set; }

    [StringLength(100, ErrorMessage = "El correo no puede superar 100 caracteres.")]
    [EmailAddress(ErrorMessage = "El correo no tiene un formato válido.")]
    public string? Correo { get; set; }

    [Required(ErrorMessage = "La fecha es obligatoria.")]
    public DateTime Fecha { get; set; }

    [Required(ErrorMessage = "La hora es obligatoria.")]
    public string Hora { get; set; } = "15:00:00";

    [Range(1, 20, ErrorMessage = "La cantidad de personas debe estar entre 1 y 20.")]
    public int CantidadPersonas { get; set; }
}

public class ReservaPublicaResponseDto
{
    public int IdReserva { get; set; }
    public int IdCliente { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public string Hora { get; set; } = string.Empty;
    public int CantidadPersonas { get; set; }
    public string Estado { get; set; } = "Pendiente";
}

public class MatchRequestDto
{
    public int? IdRazaPreferida { get; set; }

    [RegularExpression("^(HM|H|M)?$", ErrorMessage = "El sexo preferido debe ser 'H', 'M' o vacío.")]
    public string? SexoPreferido { get; set; }

    [RegularExpression("^(Cachorro|Joven|Adulto|Cualquiera)?$", ErrorMessage = "Etapa de edad no válida.")]
    public string? EtapaEdad { get; set; }

    public bool TieneOtrosGatos { get; set; }
    public bool HayNinosEnCasa { get; set; }
    public bool BuscaCalma { get; set; }
}

public class GatoMatchResponseDto
{
    public int IdGato { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int IdRaza { get; set; }
    public string RazaNombre { get; set; } = string.Empty;
    public string? ImagenRuta { get; set; }
    public DateTime? FechaNacimiento { get; set; }
    public string Sexo { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public int Compatibilidad { get; set; }
    public string Motivo { get; set; } = string.Empty;
}