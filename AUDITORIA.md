# Sistema de Auditoría de Usuarios con Claims Extendidos

## Descripción
El sistema de auditoría automáticamente registra qué usuario creó o modificó cada entidad en la base de datos, junto con las fechas correspondientes. Adicionalmente, el sistema JWT incluye claims extendidos con información adicional del usuario para futuros usos.

## Componentes Implementados

### 1. AuditableEntity (Base Class)
```csharp
public abstract class AuditableEntity
{
    public string? usuario_creacion { get; set; }
    public DateTime fecha_creacion { get; set; }
    public string? usuario_modificacion { get; set; }
    public DateTime? fecha_modificacion { get; set; }
}
```

### 2. CurrentUserDto
DTO que contiene toda la información del usuario actual disponible en los claims:
```csharp
public class CurrentUserDto
{
    public int IdsegUsuario { get; set; }
    public int IdsegPerfil { get; set; }
    public int IdsegSucursal { get; set; }
    public int IdsegPersona { get; set; }
    public string Usuario { get; set; }
    public string? Cargo { get; set; }
    public bool Estado { get; set; }
}
```

### 3. ICurrentUserService - Extendido
Interfaz expandida con métodos para obtener información específica del usuario:
```csharp
public interface ICurrentUserService
{
    string? GetCurrentUser();
    int? GetCurrentUserId();
    int? GetCurrentUserPerfil();
    int? GetCurrentUserSucursal();
    int? GetCurrentUserPersona();
    CurrentUserDto? GetCurrentUserInfo();
}
```

### 4. CurrentUserService - Implementación Completa
Implementación que extrae toda la información del usuario desde los claims JWT:
- Obtiene datos individuales: ID, perfil, sucursal, persona
- Proporciona información completa del usuario en un solo objeto
- Maneja casos donde no hay usuario autenticado

### 5. JwtProvider - Expandido
Ahora incluye dos métodos de generación de tokens:
```csharp
public interface IJwtProvider
{
    string Generate(string username);           // Método básico
    string Generate(SegUsuario usuario);        // Método completo con todos los claims
}
```

### 6. Claims JWT Incluidos
El token JWT ahora incluye los siguientes claims:
- `sub`: Nombre de usuario
- `unique_name`: Nombre de usuario
- `idseg_usuario`: ID del usuario
- `idseg_perfil`: ID del perfil
- `idseg_sucursal`: ID de la sucursal
- `idseg_persona`: ID de la persona
- `cargo`: Cargo del usuario
- `estado`: Estado activo/inactivo

## Entidades Auditadas
Las siguientes entidades heredan de `AuditableEntity` y son auditadas automáticamente:
- `Empleador`
- `Empleado`

## Configuración en Program.cs
```csharp
// Servicios necesarios para la auditoría
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
```

## Cómo Funciona

### Auditoría Básica (Automática)
1. **Creación de Entidad**: Cuando se crea una nueva entidad, se asigna:
   - `usuario_creacion` = Nombre de usuario del JWT
   - `fecha_creacion` = DateTime.Now

2. **Modificación de Entidad**: Cuando se modifica una entidad, se asigna:
   - `usuario_modificacion` = Nombre de usuario del JWT
   - `fecha_modificacion` = DateTime.Now

### Claims Extendidos (Disponibles para uso futuro)
Los claims adicionales están disponibles para cualquier funcionalidad que necesites implementar:
- Filtrado por sucursal
- Control de acceso por perfil
- Reportes por usuario específico
- Etc.

## Endpoints de Prueba

### GET /api/test/current-user
Muestra información completa del usuario actual, incluyendo todos los claims JWT y datos individuales.

### POST /api/test/audit-test
Crea y modifica un empleador de prueba para verificar que la auditoría básica funciona correctamente.

### GET /api/test/user-context-example
Demuestra cómo acceder a la información extendida del usuario para futuros usos.

## Uso en Controladores

### Auditoría (Automática)
No se requiere código adicional. La auditoría es completamente automática cuando se llama a `SaveChangesAsync()`.

### Acceso a Información Extendida del Usuario
```csharp
// Obtener usuario actual (solo nombre)
var currentUser = _currentUserService.GetCurrentUser();

// Obtener ID del usuario
var userId = _currentUserService.GetCurrentUserId();

// Obtener información completa
var userInfo = _currentUserService.GetCurrentUserInfo();
if (userInfo != null)
{
    var sucursal = userInfo.IdsegSucursal;
    var perfil = userInfo.IdsegPerfil;
    // ... usar la información para futuros objetivos
}
```

### Ejemplo de Filtrado por Contexto de Usuario
```csharp
var userInfo = _currentUserService.GetCurrentUserInfo();
var datos = await _context.MiEntidad
    .Where(e => e.IdSucursal == userInfo.IdsegSucursal)
    .ToListAsync();
```

## Consideraciones de Seguridad
- Todos los datos se obtienen de claims JWT validados
- Si no hay usuario autenticado, se asigna "Sistema" y valores null para IDs
- Los claims se validan automáticamente por el middleware JWT
- La información del usuario se obtiene del contexto HTTP seguro

## Ejemplo de Respuesta de Auditoría
```json
{
  "id": 123,
  "razonSocial": "Empresa Test",
  "nit": "1234567890",
  "usuario_creacion": "admin",
  "fecha_creacion": "2026-01-28T10:30:00",
  "usuario_modificacion": "admin",
  "fecha_modificacion": "2026-01-28T10:35:00"
}
```

## Casos de Uso Futuros Disponibles

Con los claims extendidos implementados, puedes fácilmente implementar:

1. **Filtrado por Sucursal**: Mostrar solo datos de la sucursal del usuario
2. **Control de Acceso**: Validar permisos basados en perfil
3. **Reportes por Usuario**: Generar reportes basados en el contexto del usuario
4. **Auditoría Detallada**: Si en el futuro necesitas más detalles, los claims ya están disponibles
5. **Personalización**: Adaptar la interfaz según el perfil del usuario

La información está disponible en los claims JWT, lista para usar cuando la necesites.