$projectName = Read-Host "Introduce el nombre del proyecto (Namespace base, ej. StatusSys)"

Write-Host "--- Creando Soluci�n y Estructura con Auditor�a Autom�tica ---" -ForegroundColor Cyan

# 1. Crear la Soluci�n
dotnet new sln -n $projectName

# 2. Crear los Proyectos con nombres de carpetas gen�ricos
dotnet new classlib -o "Domain"
dotnet new classlib -o "Application"
dotnet new classlib -o "Infrastructure"
dotnet new webapi -o "API" --use-controllers
dotnet new blazorwasm -o "WEB"

# 3. Agregar Proyectos a la Soluci�n
dotnet sln add (ls **/*.csproj)

# 4. Estructura de Carpetas F�sica interna
$folders = @(
    "Domain/Entities", "Domain/Common", "Domain/Interfaces",
    "Application/Features", "Application/DTOs", "Application/Common/Mappings", "Application/Common/Interfaces",
    "Infrastructure/Persistence/Contexts", "Infrastructure/Persistence/Migrations", "Infrastructure/Persistence/Repositories", "Infrastructure/Services"
)
foreach ($folder in $folders) { New-Item -ItemType Directory -Force -Path $folder }

# 5. Referencias de Proyectos
dotnet add "Application/Application.csproj" reference "Domain/Domain.csproj"
dotnet add "Infrastructure/Infrastructure.csproj" reference "Application/Application.csproj"
dotnet add "API/API.csproj" reference "Infrastructure/Infrastructure.csproj"
dotnet add "API/API.csproj" reference "Application/Application.csproj"

# 6. Instalaci�n de Paquetes NuGet
Write-Host "--- Instalando Paquetes NuGet ---" -ForegroundColor Magenta
dotnet add "Application/Application.csproj" package MediatR
dotnet add "Application/Application.csproj" package Microsoft.EntityFrameworkCore
dotnet add "Infrastructure/Infrastructure.csproj" package Npgsql.EntityFrameworkCore.PostgreSQL
dotnet add "API/API.csproj" package Npgsql.EntityFrameworkCore.PostgreSQL
dotnet add "API/API.csproj" package Microsoft.EntityFrameworkCore.Design
dotnet add "API/API.csproj" package Swashbuckle.AspNetCore.SwaggerUI

# 7. Crear la Clase Base Auditable (Domain)
$auditableContext = @"
namespace $projectName.Domain.Common;

public abstract class AuditableEntity
{
    public string? usuario_creacion { get; set; }
    public DateTime fecha_creacion { get; set; }
    public string? usuario_modificacion { get; set; }
    public DateTime? fecha_modificacion { get; set; }
}
"@
Set-Content -Path "Domain/Common/AuditableEntity.cs" -Value $auditableContext

# 8. Marcador de MediatR e Interfaz DbContext (Application)
$markerContext = "namespace $projectName.Application.Common.Interfaces; public interface IApplicationMarker {}"
Set-Content -Path "Application/Common/Interfaces/IApplicationMarker.cs" -Value $markerContext

$interfaceContext = @"
using Microsoft.EntityFrameworkCore;

namespace $projectName.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
"@
Set-Content -Path "Application/Common/Interfaces/IApplicationDbContext.cs" -Value $interfaceContext

# 9. Crear el DbContext con L�gica de Bolivia (Infrastructure)
$dbContextContext = @"
using Microsoft.EntityFrameworkCore;
using $projectName.Domain.Common;
using $projectName.Application.Common.Interfaces;

namespace $projectName.Infrastructure.Persistence.Contexts;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Configuraci�n para Bolivia (GMT-4)
        
        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.FechaCreacion = DateTime.Now;
                    entry.Entity.UsuarioCreacion = null;
                    break;
                case EntityState.Modified:
                    entry.Entity.FechaModificacion = DateTime.Now;
                    entry.Entity.UsuarioModificacion = null;
                    break;
            }
        }
        return await base.SaveChangesAsync(cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }
}
"@
Set-Content -Path "Infrastructure/Persistence/Contexts/ApplicationDbContext.cs" -Value $dbContextContext

# 10. Configuraci�n appsettings y Program.cs
$appSettingsContext = @'
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=192.168.10.160;Port=5432;Database=APPALMACEN;Username=cristianmamani;Password=cmamani"
  }
}
'@
Set-Content -Path "API/appsettings.Development.json" -Value $appSettingsContext

$programContext = @"
using Microsoft.EntityFrameworkCore;
using $projectName.Infrastructure.Persistence.Contexts;
using $projectName.Application.Common.Interfaces;

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IApplicationDbContext>(provider => 
    provider.GetRequiredService<ApplicationDbContext>());

builder.Services.AddCors(options => {
    options.AddPolicy("AllowBlazor", policy => 
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

builder.Services.AddMediatR(cfg => {
    cfg.RegisterServicesFromAssembly(typeof(IApplicationMarker).Assembly);
});

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => {
        options.SwaggerEndpoint("/openapi/v1.json", "$projectName API v1");
        options.RoutePrefix = string.Empty;
    });
}
app.UseHttpsRedirection();
app.UseCors("AllowBlazor");
app.MapControllers();
app.Run();
"@
Set-Content -Path "API/Program.cs" -Value $programContext

Write-Host "--- �PROYECTO $projectName CREADO CON AUDITORÍA GMT-4! ---" -ForegroundColor Green