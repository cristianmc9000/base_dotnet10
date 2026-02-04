using Domain.Entities.Sisub;
using Microsoft.EntityFrameworkCore;

namespace Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Empleador> Empleadores { get; }
    DbSet<Empleado> Empleados { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
