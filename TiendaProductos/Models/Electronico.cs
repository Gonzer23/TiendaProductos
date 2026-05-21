using System.ComponentModel.DataAnnotations;

namespace TiendaProductos.Models;

public class Electronico : Producto
{
    [Required(ErrorMessage = "El tiempo de garantía es obligatorio")]
    public string TiempoGarantia { get; set; } = string.Empty;

    [Required(ErrorMessage = "El voltaje es obligatorio")]
    public string Voltaje { get; set; } = string.Empty;
}