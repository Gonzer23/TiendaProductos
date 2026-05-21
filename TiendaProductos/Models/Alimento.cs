using System.ComponentModel.DataAnnotations;

namespace TiendaProductos.Models;

public class Alimento : Producto
{
    [Required(ErrorMessage = "La fecha de vencimiento es obligatoria")]
    public DateTime FechaVencimiento { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "La unidad de medida es obligatoria")]
    public string UnidadMedida { get; set; } = string.Empty;
}