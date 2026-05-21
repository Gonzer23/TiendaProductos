using System.ComponentModel.DataAnnotations;

namespace TiendaProductos.Models;

public class Libro : Producto
{
    [Required(ErrorMessage = "La editorial es obligatoria")]
    public string Editorial { get; set; } = string.Empty;

    [Required(ErrorMessage = "La categoría es obligatoria")]
    public string Categoria { get; set; } = string.Empty;

    [Required(ErrorMessage = "El autor es obligatorio")]
    public string Autor { get; set; } = string.Empty;
}