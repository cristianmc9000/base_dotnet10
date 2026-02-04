using Domain.Entities.Seguridad;
using Microsoft.EntityFrameworkCore;

namespace Application.Common.Interfaces;

public interface ISecurityDbContext
{
    DbSet<SegUsuario> SegUsuarios { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}