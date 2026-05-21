using System.ComponentModel.DataAnnotations;

namespace TiendaProductos.Models;

public class Producto
{
    [Required(ErrorMessage = "El código del producto es obligatorio")]
    public string Codigo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre del producto es obligatorio")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La descripción del producto es obligatoria")]
    public string Descripcion { get; set; } = string.Empty;

    [Range(0.01, 100000, ErrorMessage = "El precio de compra debe ser mayor a 0")]
    public decimal PrecioCompra { get; set; }

    [Range(0.01, 100000, ErrorMessage = "El precio de venta debe ser mayor a 0")]
    public decimal PrecioVenta { get; set; }
}