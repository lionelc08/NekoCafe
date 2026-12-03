using System.ComponentModel.DataAnnotations;

namespace NekoCafeAPI.Models;

public class AdopcionCreateDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un gato válido.")]
    public int IdGato { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un cliente válido.")]
    public int IdCliente { get; set; }

    public DateTime? Fecha { get; set; }

    [StringLength(250, ErrorMessage = "Las observaciones no pueden superar 250 caracteres.")]
    public string? Observaciones { get; set; }
}

public class AdopcionResponseDto
{
    public int IdAdopcion { get; set; }
    public int IdGato { get; set; }
    public string GatoNombre { get; set; } = string.Empty;
    public string RazaNombre { get; set; } = string.Empty;
    public int IdCliente { get; set; }
    public string ClienteNombre { get; set; } = string.Empty;
    public string ClienteCedula { get; set; } = string.Empty;
    public int IdUsuario { get; set; }
    public string RegistradoPor { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public string? Observaciones { get; set; }
    public string EstadoGato { get; set; } = string.Empty;
}

public class ProductoWriteDto
{
    [Required(ErrorMessage = "El nombre del producto es obligatorio.")]
    [StringLength(80, ErrorMessage = "El nombre no puede superar 80 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La categoría es obligatoria.")]
    [StringLength(30, ErrorMessage = "La categoría no puede superar 30 caracteres.")]
    public string Categoria { get; set; } = string.Empty;

    [Range(0.01, 999999.99, ErrorMessage = "El precio debe ser mayor que 0.")]
    public decimal Precio { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo.")]
    public int Stock { get; set; }
}

public class ProductoResponseDto
{
    public int IdProducto { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int Stock { get; set; }
}

public class DetallePedidoCreateDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un producto válido.")]
    public int IdProducto { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor que 0.")]
    public int Cantidad { get; set; }

    [Range(0.01, 999999.99, ErrorMessage = "El costo unitario debe ser mayor que 0.")]
    public decimal CostoUnitario { get; set; }
}

public class PedidoCreateDto
{
    [Required(ErrorMessage = "El proveedor es obligatorio.")]
    [StringLength(100, ErrorMessage = "El proveedor no puede superar 100 caracteres.")]
    public string Proveedor { get; set; } = string.Empty;

    public DateTime? FechaPedido { get; set; }

    [Required(ErrorMessage = "Debe incluir al menos un producto en el pedido.")]
    [MinLength(1, ErrorMessage = "Debe incluir al menos un producto en el pedido.")]
    public List<DetallePedidoCreateDto> Detalles { get; set; } = new();
}

public class DetallePedidoResponseDto
{
    public int IdDetalle { get; set; }
    public int IdProducto { get; set; }
    public string ProductoNombre { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public decimal CostoUnitario { get; set; }
    public decimal Subtotal { get; set; }
}

public class PedidoResponseDto
{
    public int IdPedido { get; set; }
    public int IdUsuario { get; set; }
    public string PedidoPor { get; set; } = string.Empty;
    public string Proveedor { get; set; } = string.Empty;
    public DateTime FechaPedido { get; set; }
    public DateTime? FechaEntrega { get; set; }
    public string Estado { get; set; } = string.Empty;
    public decimal Total { get; set; }
    public List<DetallePedidoResponseDto> Detalles { get; set; } = new();
}