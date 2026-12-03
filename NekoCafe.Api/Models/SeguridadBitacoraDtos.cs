using System.ComponentModel.DataAnnotations;

namespace NekoCafeAPI.Models;

public class UsuarioCreateDto
{
    [Required(ErrorMessage = "El nombre de usuario es obligatorio.")]
    [StringLength(30, ErrorMessage = "El nombre de usuario no puede superar 30 caracteres.")]
    public string NombreUsuario { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [MinLength(4, ErrorMessage = "La contraseña debe tener al menos 4 caracteres.")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre completo es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre completo no puede superar 100 caracteres.")]
    public string NombreCompleto { get; set; } = string.Empty;

    [Required(ErrorMessage = "El rol es obligatorio.")]
    [RegularExpression("^(Admin|Empleado)$", ErrorMessage = "El rol debe ser Admin o Empleado.")]
    public string Rol { get; set; } = "Empleado";

    public bool Activo { get; set; } = true;
}

public class UsuarioUpdateDto
{
    [Required(ErrorMessage = "El nombre de usuario es obligatorio.")]
    [StringLength(30, ErrorMessage = "El nombre de usuario no puede superar 30 caracteres.")]
    public string NombreUsuario { get; set; } = string.Empty;

    [MinLength(4, ErrorMessage = "Si envía contraseña, debe tener al menos 4 caracteres.")]
    public string? Password { get; set; }

    [Required(ErrorMessage = "El nombre completo es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre completo no puede superar 100 caracteres.")]
    public string NombreCompleto { get; set; } = string.Empty;

    [Required(ErrorMessage = "El rol es obligatorio.")]
    [RegularExpression("^(Admin|Empleado)$", ErrorMessage = "El rol debe ser Admin o Empleado.")]
    public string Rol { get; set; } = "Empleado";

    public bool Activo { get; set; } = true;
}

public class UsuarioResponseDto
{
    public int IdUsuario { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;
    public string NombreCompleto { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
    public bool Activo { get; set; }
}

public class BitacoraResponseDto
{
    public int IdBitacora { get; set; }
    public int? IdUsuario { get; set; }
    public string UsuarioNombre { get; set; } = "Sistema / Anónimo";
    public string Accion { get; set; } = string.Empty;
    public string? Modulo { get; set; }
    public string? Detalle { get; set; }
    public DateTime FechaHora { get; set; }
}