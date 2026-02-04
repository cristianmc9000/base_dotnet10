using Domain.Common;

namespace Domain.Entities.Sisub;

public class Empleado : AuditableEntity
{
    public int Id { get; set; }
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string Ci { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Telefono { get; set; }
    public DateTime FechaIngreso { get; set; }
    public decimal Salario { get; set; }
    public string Cargo { get; set; } = string.Empty;
    public bool Estado { get; set; } = true;
    
    // Relación con Empleador
    public int EmpleadorId { get; set; }
    public virtual Empleador Empleador { get; set; } = null!;
}