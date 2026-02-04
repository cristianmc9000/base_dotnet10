using System.ComponentModel.DataAnnotations;

namespace WEB.Models;

public class CreateEmpleadorModel
{
    [Required(ErrorMessage = "La razón social es requerida")]
    public string RazonSocial { get; set; } = string.Empty;

    [Required(ErrorMessage = "El NIT es requerido")]
    public string Nit { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "El email no tiene un formato válido")]
    public string? Email { get; set; }

    public string? Telefono { get; set; }

    public string? Direccion { get; set; }
}