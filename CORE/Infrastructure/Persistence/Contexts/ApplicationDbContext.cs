using Microsoft.EntityFrameworkCore;
using Domain.Common;
using Application.Common.Interfaces;
using Domain.Entities.Sisub;

namespace Infrastructure.Persistence.Contexts;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    private readonly ICurrentUserService _currentUserService;

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, ICurrentUserService currentUserService) 
        : base(options) 
    {
        _currentUserService = currentUserService;
    }
    
    // DbSets
    public DbSet<Empleador> Empleadores { get; set; } = null!;
    public DbSet<Empleado> Empleados { get; set; } = null!;

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var currentUser = _currentUserService.GetCurrentUser();

        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.fecha_creacion = DateTime.Now;
                    entry.Entity.usuario_creacion = currentUser;
                    break;
                case EntityState.Modified:
                    entry.Entity.fecha_modificacion = DateTime.Now;
                    entry.Entity.usuario_modificacion = currentUser;
                    break;
            }
        }
        return await base.SaveChangesAsync(cancellationToken);
    }

    // protected override void OnModelCreating(ModelBuilder modelBuilder)
    // {
    //     // Configuración de relaciones
    //     modelBuilder.Entity<Empleado>()
    //         .HasOne(e => e.Empleador)
    //         .WithMany(emp => emp.Empleados)
    //         .HasForeignKey(e => e.EmpleadorId)
    //         .OnDelete(DeleteBehavior.Restrict);

    //     // Datos de usuarios por defecto
    //     modelBuilder.Entity<Usuarios>().HasData(
    //         new Usuarios
    //         {
    //             id = 1,
    //             username = "admin",
    //             password = "admin123", // En producción debería estar hasheada
    //             fecha_creacion = new DateTime(2026, 1, 28, 0, 0, 0)
    //         },
    //         new Usuarios
    //         {
    //             id = 2,
    //             username = "empleador",
    //             password = "empleador123", // En producción debería estar hasheada
    //             fecha_creacion = new DateTime(2026, 1, 28, 0, 0, 0)
    //         }
    //     );

    //     // Datos de empleadores por defecto
    //     modelBuilder.Entity<Empleador>().HasData(
    //         new Empleador
    //         {
    //             Id = 1,
    //             RazonSocial = "Empresa Demo S.R.L.",
    //             Nit = "1234567890",
    //             Email = "contacto@empresademo.com",
    //             Telefono = "591-2-2345678",
    //             Direccion = "Av. Principal #123, La Paz",
    //             Estado = true,
    //             fecha_creacion = new DateTime(2026, 1, 28, 0, 0, 0)
    //         },
    //         new Empleador
    //         {
    //             Id = 2,
    //             RazonSocial = "Servicios Integrales LTDA.",
    //             Nit = "0987654321",
    //             Email = "info@serviciosintegrales.com",
    //             Telefono = "591-2-2876543",
    //             Direccion = "Calle Comercio #456, Santa Cruz",
    //             Estado = true,
    //             fecha_creacion = new DateTime(2026, 1, 28, 0, 0, 0)
    //         }
    //     );

    //     // Datos de empleados por defecto
    //     modelBuilder.Entity<Empleado>().HasData(
    //         new Empleado
    //         {
    //             Id = 1,
    //             Nombres = "Juan Carlos",
    //             Apellidos = "Pérez López",
    //             Ci = "12345678",
    //             Email = "juan.perez@empresademo.com",
    //             Telefono = "591-7-1234567",
    //             FechaIngreso = new DateTime(2024, 1, 15),
    //             Salario = 5000.00m,
    //             Cargo = "Desarrollador Senior",
    //             EmpleadorId = 1,
    //             Estado = true,
    //             fecha_creacion = new DateTime(2026, 1, 28, 0, 0, 0)
    //         },
    //         new Empleado
    //         {
    //             Id = 2,
    //             Nombres = "María Elena",
    //             Apellidos = "García Morales",
    //             Ci = "87654321",
    //             Email = "maria.garcia@serviciosintegrales.com",
    //             Telefono = "591-7-7654321",
    //             FechaIngreso = new DateTime(2023, 6, 10),
    //             Salario = 4500.00m,
    //             Cargo = "Analista de Sistemas",
    //             EmpleadorId = 2,
    //             Estado = true,
    //             fecha_creacion = new DateTime(2026, 1, 28, 0, 0, 0)
    //         }
    //     );
    // }
}
               