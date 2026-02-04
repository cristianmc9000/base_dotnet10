using System.ComponentModel.DataAnnotations;

namespace WEB.Models;

public class CreateEmpleadoModel
{
    [Required(ErrorMessage = "Los nombres son requeridos")]
    public string Nombres { get; set; } = string.Empty;

    [Required(ErrorMessage = "Los apellidos son requeridos")]
    public string Apellidos { get; set; } = string.Empty;

    [Required(ErrorMessage = "El CI es requerido")]
    public string Ci { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "El email no tiene un formato válido")]
    public string? Email { get; set; }

    public string? Telefono { get; set; }

    [Required(ErrorMessage = "La fecha de ingreso es requerida")]
    public DateTime FechaIngreso { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "El salario es requerido")]
    [Range(0.01, double.MaxValue, ErrorMessage = "El salario debe ser mayor a 0")]
    public decimal Salario { get; set; }

    [Required(ErrorMessage = "El cargo es requerido")]
    public string Cargo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Debe seleccionar un empleador")]
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un empleador válido")]
    public int EmpleadorId { get; set; }
}