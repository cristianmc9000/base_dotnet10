namespace Application.DTOs;

public class EmpleadorDto
{
    public int Id { get; set; }
    public string RazonSocial { get; set; } = string.Empty;
    public string Nit { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Telefono { get; set; }
    public string? Direccion { get; set; }
    public bool Estado { get; set; }
    public DateTime FechaCreacion { get; set; }
    public int TotalEmpleados { get; set; }
}