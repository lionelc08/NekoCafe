using System.ComponentModel.DataAnnotations;

namespace NekoCafeAPI.Models;

public class RazaCreateDto
{
    [Required(ErrorMessage = "El nombre de la raza es obligatorio.")]
    [StringLength(50, ErrorMessage = "El nombre no puede superar 50 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(255, ErrorMessage = "La ruta de imagen no puede superar 255 caracteres.")]
    public string? ImagenRuta { get; set; }
}

public class RazaResponseDto
{
    public int IdRaza { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? ImagenRuta { get; set; }
}

public class GatoWriteDto
{
    [Required(ErrorMessage = "El nombre del gato es obligatorio.")]
    [StringLength(50, ErrorMessage = "El nombre no puede superar 50 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una raza válida.")]
    public int IdRaza { get; set; }

    public DateTime? FechaNacimiento { get; set; }

    [Required(ErrorMessage = "El sexo es obligatorio.")]
    [RegularExpression("^[HM]$", ErrorMessage = "El sexo debe ser 'H' o 'M'.")]
    public string Sexo { get; set; } = "M";

    [Required(ErrorMessage = "El estado es obligatorio.")]
    [RegularExpression("^(Disponible|Residente|Adoptado)$", ErrorMessage = "El estado debe ser Disponible, Residente o Adoptado.")]
    public string Estado { get; set; } = "Disponible";

    [Required(ErrorMessage = "La fecha de ingreso es obligatoria.")]
    public DateTime FechaIngreso { get; set; } = DateTime.Today;
}

public class GatoResponseDto
{
    public int IdGato { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int IdRaza { get; set; }
    public string RazaNombre { get; set; } = string.Empty;
    public string? ImagenRuta { get; set; }
    public DateTime? FechaNacimiento { get; set; }
    public string Sexo { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public DateTime FechaIngreso { get; set; }
}