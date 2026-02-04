using Domain.Common;

namespace Domain.Entities.Sisub;

public class Empleador : AuditableEntity
{
    public int Id { get; set; }
    public string RazonSocial { get; set; } = string.Empty;
    public string Nit { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Telefono { get; set; }
    public string? Direccion { get; set; }
    public bool Estado { get; set; } = true;
    
    // Relaciones
    public virtual ICollection<Empleado> Empleados { get; set; } = new List<Empleado>();
}