namespace Domain.Common;

public abstract class AuditableEntity
{
    public string? usuario_creacion { get; set; }
    public DateTime fecha_creacion { get; set; }
    public string? usuario_modificacion { get; set; }
    public DateTime? fecha_modificacion { get; set; }
}