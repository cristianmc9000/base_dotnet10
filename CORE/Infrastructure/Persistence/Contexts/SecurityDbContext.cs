using Microsoft.EntityFrameworkCore;
using Domain.Entities.Seguridad;
using Application.Common.Interfaces;

namespace Infrastructure.Persistence.Contexts;

public class SecurityDbContext : DbContext, ISecurityDbContext
{
    public SecurityDbContext(DbContextOptions<SecurityDbContext> options) : base(options) { }

    public DbSet<SegUsuario> SegUsuarios { get; set; } = null!;

    // protected override void OnModelCreating(ModelBuilder modelBuilder)
    // {
    //     // Configuración específica para la entidad SegUsuario
    //     modelBuilder.Entity<SegUsuario>(entity =>
    //     {
    //         entity.ToTable("seg_usuario", "public");
    //         entity.HasKey(e => e.IdSegUsuario);
            
    //         // Configurar la secuencia para el ID
    //         entity.Property(e => e.IdSegUsuario)
    //             .HasDefaultValueSql("nextval('sq_seg_usuario'::regclass)");

    //         // Configurar índices únicos
    //         entity.HasIndex(e => e.Usuario)
    //             .IsUnique()
    //             .HasDatabaseName("seg_usuario_usuario_key");

    //         // Configurar valores por defecto
    //         entity.Property(e => e.Estado)
    //             .HasDefaultValue(true);
    //     });

    //     base.OnModelCreating(modelBuilder);
    // }
}