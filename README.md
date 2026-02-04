# Base .NET 10 - Clean Architecture Template

Este es un proyecto base empresarial que implementa **Clean Architecture** con **CQRS**. El sistema incluye autenticación JWT integrada con base de datos de seguridad existente, auditoría automática y una interfaz web moderna con Blazor WebAssembly. Perfecto como punto de partida para proyectos empresariales.

## 🏗️ Arquitectura

El proyecto implementa **Clean Architecture** con las siguientes capas:

### Capas del Sistema

- **API**: Capa de presentación (ASP.NET Core REST API)
- **WEB**: Capa de presentación (Blazor WebAssembly)
- **CORE/Application**: Lógica de aplicación (CQRS, DTOs, Servicios)
- **CORE/Domain**: Modelos de negocio (Entidades, Value Objects)
- **CORE/Infrastructure**: Implementaciones técnicas (EF Core, JWT, Servicios)

### Patrones Implementados

- **CQRS (Command Query Responsibility Segregation)**
- **Mediator Pattern** (MediatR)
- **Repository Pattern** (implícito con IApplicationDbContext)
- **Dependency Injection**
- **JWT Authentication con Claims Extendidos**
- **Auditoría Automática**
- **Dual Database Architecture**

## 🚀 Tecnologías

- **.NET 10.0**
- **ASP.NET Core Web API**
- **Blazor WebAssembly**
- **Entity Framework Core**
- **PostgreSQL** (Dual Database)
- **MediatR**
- **JWT Bearer Authentication**
- **Blazor Bootstrap 3.4.0**
- **MD5 Hash Compatibility**

## 📁 Estructura del Proyecto

```
base_dotnet10.sln
├── API/                          # Web API
│   ├── Controllers/              # Controladores REST
│   ├── Program.cs               # Configuración de la API
│   └── appsettings.json         # Configuración
├── CORE/
│   ├── Application/             # Lógica de aplicación
│   │   ├── Features/            # CQRS Commands/Queries
│   │   ├── DTOs/                # Data Transfer Objects
│   │   ├── Common/              # Interfaces y configuraciones
│   │   └── Services/            # Interfaces de servicios
│   ├── Domain/                  # Modelos de dominio
│   │   ├── Entities/            # Entidades del negocio
│   │   └── Common/              # Clases base
│   └── Infrastructure/          # Implementaciones técnicas
│       ├── Persistence/         # Contexto de base de datos
│       ├── Identity/            # Autenticación JWT
│       └── Services/            # Implementaciones de servicios
└── WEB/                         # Frontend Blazor WebAssembly
    ├── Pages/                   # Páginas Razor
    ├── Services/                # Servicios del frontend
    ├── Components/              # Componentes reutilizables
    └── Program.cs               # Configuración del frontend
```

## 🎯 Funcionalidades Implementadas

### Backend (API)
- ✅ **Autenticación JWT con Claims Extendidos**
  - Integración con base de datos de seguridad existente
  - Hash MD5 compatible con sistemas legacy
  - Claims personalizados (usuario, perfil, sucursal, persona)
  - Tokens con duración configurable
- ✅ **Auditoría Automática**
  - Registro automático de usuario_creacion/fecha_creacion
  - Registro automático de usuario_modificacion/fecha_modificacion
  - Basado en claims JWT del usuario autenticado
- ✅ **CRUD con CQRS Pattern**
  - Commands para operaciones de escritura
  - Queries para operaciones de lectura
- ✅ **Dual Database Architecture**
  - Base de datos principal (datos de negocio)
  - Base de datos de seguridad (usuarios)
- ✅ **Validaciones de negocio**
- ✅ **Swagger/OpenAPI con autenticación JWT**
- ✅ **CORS configurado para Blazor**
- ✅ **Endpoints de prueba y diagnóstico**

### Frontend (Blazor WebAssembly)
- ✅ **Autenticación JWT**
  - Login con validación
  - Manejo automático de tokens
  - Redirección automática al expirar
- ✅ **Gestión de Entidades**
  - Listas con datos completos
  - Formularios de creación y edición
- ✅ **Interfaz responsiva con Blazor Bootstrap 3.4.0**
- ✅ **Formularios con validación**
- ✅ **Componentes reutilizables**
  - LoadingShow, MessageShow, SnackbarShow
  - ConfirmationDialog
  - TokenExpirationInitializer
  - Ejemplo.razor con componentes base

## 🛠️ Configuración y Ejecución

### Inicio Rápido

```bash
# 1. Clonar y compilar
git clone <tu-repositorio>
cd base_dotnet10
dotnet build

# 2. Configurar PowerShell Profile (opcional)
. $PROFILE  # Si ya tienes las funciones configuradas

# 3. Ejecutar migraciones
m-up  # Con PowerShell functions
# O método tradicional: cd API && dotnet ef database update

# 4. Ejecutar API y Frontend
cd API && dotnet run  # Terminal 1
cd WEB && dotnet run  # Terminal 2
```

### Prerrequisitos
- .NET 10.0 SDK
- PostgreSQL (2 bases de datos)
- Visual Studio 2022 o VS Code

### 1. Configurar Bases de Datos

El sistema utiliza **dos bases de datos PostgreSQL**:

#### Base de Datos Principal (Datos de Negocio)
```json
"DefaultConnection": "Host=tu-servidor;Port=5432;Database=TU_DB_PRINCIPAL;Username=tu-usuario;Password=tu-password"
```

#### Base de Datos de Seguridad (Usuarios)
```json
"SecurityConnection": "Host=tu-servidor;Database=TU_DB_SEGURIDAD;Username=tu-usuario;Password=tu-password"
```

Actualiza las cadenas de conexión en `API/appsettings.json` y `API/appsettings.Development.json`.

### 2. Preparar Usuario de Prueba

Ejecuta en la base de datos de seguridad:

```sql
-- Crear usuario de prueba (password: admin123)
INSERT INTO public.seg_usuario 
(idseg_perfil, idseg_sucursal, idseg_persona, usuario, password, estado, cargo, fecha_creacion)
VALUES 
(1, 1, 1, 'admin', '0192023a7bbd73250516f069df18b500', true, 'Administrador', NOW());
```

### 3. Configurar Profile de PowerShell (Opcional pero Recomendado)

Para facilitar el trabajo con migraciones, puedes configurar funciones de PowerShell:

#### Crear/Editar el Profile de PowerShell
```powershell
# Verificar si existe el profile
Test-Path $PROFILE

# Si no existe, crearlo
if (!(Test-Path $PROFILE)) { New-Item -Path $PROFILE -ItemType File -Force }

# Editar el profile
notepad $PROFILE
```

#### Agregar las Funciones de Migración
Copia y pega este contenido en tu `$PROFILE`:

```powershell
# Migraciones: m-add "Nombre" "Contexto(opcional)"
function m-add {
    $name = $args[0]
    # Si no pasas el segundo argumento, usa ApplicationDbContext por defecto
    $context = if ($args[1]) { $args[1] } else { "ApplicationDbContext" }
    
    Write-Host "Creando migración [$name] para el contexto [$context]..." -ForegroundColor Cyan
    
    # La ruta del proyecto ahora incluye la carpeta CORE
    dotnet ef migrations add $name `
        --context $context `
        --project CORE/Infrastructure `
        --startup-project API `
        -o "Persistence/Migrations/$context"
}

# Actualizar DB: m-up "Contexto(opcional)"
function m-up {
    $context = if ($args[0]) { $args[0] } else { "ApplicationDbContext" }
    
    Write-Host "Actualizando base de datos para el contexto [$context]..." -ForegroundColor Green
    
    dotnet ef database update `
        --context $context `
        --project CORE/Infrastructure `
        --startup-project API
}

# Listar migraciones: m-list "Contexto(opcional)"
function m-list {
    $context = if ($args[0]) { $args[0] } else { "ApplicationDbContext" }
    
    dotnet ef migrations list `
        --context $context `
        --project CORE/Infrastructure `
        --startup-project API
}
```

#### Recargar el Profile
```powershell
# Recargar el profile en la sesión actual
. $PROFILE
```

#### Uso de las Funciones
```powershell
# Crear migración para ApplicationDbContext (por defecto)
m-add "InitialCreate"

# Crear migración para SecurityDbContext
m-add "AddUsers" "SecurityDbContext"

# Actualizar base de datos principal
m-up

# Actualizar base de datos de seguridad
m-up "SecurityDbContext"

# Listar migraciones
m-list
m-list "SecurityDbContext"
```

### 4. Ejecutar Migraciones

```bash
# Método tradicional
cd API
dotnet ef database update

# O usando las funciones de PowerShell (si configuraste el profile)
m-up
```

### 5. Ejecutar la API

```bash
cd API
dotnet run
```

La API estará disponible en:
- **API**: `http://localhost:5127`
- **Swagger UI**: `http://localhost:5127` (raíz)

### 6. Ejecutar el Frontend

```bash
cd WEB
dotnet run
```

El frontend estará disponible en: `http://localhost:5167`

## 🔐 Autenticación y Seguridad

### Sistema de Autenticación Dual

El sistema implementa autenticación JWT integrada con base de datos de seguridad existente:

#### Características
- **Hash MD5**: Compatible con sistemas legacy
- **Claims Extendidos**: Usuario, perfil, sucursal, persona
- **Dual Database**: Separación de datos de negocio y seguridad
- **Auditoría Automática**: Basada en claims JWT

### Usuarios de Prueba

Para crear usuarios adicionales, usa el hash MD5:

```bash
# Generar hash MD5 para una contraseña
GET /api/test/md5/{password}

# Ejemplo: admin123 = 0192023a7bbd73250516f069df18b500
```

### Endpoints de Autenticación

- `POST /api/auth/login` - Iniciar sesión
- `GET /api/auth/health` - Verificar estado de la API

### Endpoints de Prueba

- `GET /api/test/md5/{password}` - Generar hash MD5
- `POST /api/test/verify-md5` - Verificar hash MD5
- `GET /api/test/current-user` - Información del usuario actual
- `POST /api/test/audit-test` - Probar auditoría automática

### Configuración JWT

```json
{
  "JwtSettings": {
    "SecretKey": "Tu_Clave_Super_Secreta_Aqui_Minimo_32_Caracteres",
    "Issuer": "tu-sistema",
    "Audience": "tu-sistema",
    "DurationInHours": 8
  }
}
```

## 📊 Datos y Entidades

### Modelo de Dominio Base

El proyecto incluye entidades de ejemplo que puedes modificar según tu dominio:

#### Entidad Base con Auditoría
```csharp
public abstract class AuditableEntity
{
    public string? usuario_creacion { get; set; }
    public DateTime fecha_creacion { get; set; }
    public string? usuario_modificacion { get; set; }
    public DateTime? fecha_modificacion { get; set; }
}
```

#### Entidad de Seguridad (Base de Datos de Seguridad)
```csharp
public class SegUsuario
{
    public int IdsegUsuario { get; set; }
    public int IdsegPerfil { get; set; }
    public int IdsegSucursal { get; set; }
    public int IdsegPersona { get; set; }
    public string Usuario { get; set; }
    public string Password { get; set; }  // Hash MD5
    public bool Estado { get; set; }
    public string? Cargo { get; set; }
    // ... campos de auditoría
}
```

### Auditoría Automática

Todas las entidades que heredan de `AuditableEntity` son auditadas automáticamente:
- **Creación**: Se asigna `usuario_creacion` y `fecha_creacion`
- **Modificación**: Se asigna `usuario_modificacion` y `fecha_modificacion`
- **Basado en JWT**: Los datos del usuario se obtienen de los claims del token

## 🔧 Ejemplos de Uso

### Autenticación

#### Login Request
```json
POST /api/auth/login
{
  "username": "admin",
  "password": "admin123"
}
```

#### Login Response
```json
{
  "username": "admin",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiracion": "2026-02-03T18:30:00"
}
```

### CQRS Commands y Queries

#### Crear Entidad (CQRS Command)

```csharp
public record CreateEntityCommand(
    string Campo1,
    string Campo2,
    string? CampoOpcional
) : IRequest<EntityDto?>;
```

#### Obtener Entidades (CQRS Query)

```csharp
public record GetEntitiesQuery() : IRequest<List<EntityDto>>;
```

### Controller con MediatR

```csharp
[HttpPost]
[Authorize]
public async Task<IActionResult> CreateEntity([FromBody] CreateEntityCommand command)
{
    var entity = await _mediator.Send(command);
    return entity != null ? CreatedAtAction(...) : BadRequest(...);
}
```

### Servicio del Frontend

```csharp
public async Task<List<EntityDto>> GetEntitiesAsync()
{
    var response = await _httpClient.GetFromJsonAsync<List<EntityDto>>("api/entities");
    return response ?? new List<EntityDto>();
}
```

### Auditoría Automática

```json
{
  "id": 123,
  "campo1": "Valor Ejemplo",
  "campo2": "Otro Valor",
  "usuario_creacion": "admin",
  "fecha_creacion": "2026-02-03T10:30:00",
  "usuario_modificacion": "admin",
  "fecha_modificacion": "2026-02-03T10:35:00"
}
```

## 🎨 Personalización y Extensión

Este proyecto está diseñado como una **base empresarial sólida**. Para adaptarlo a tu dominio específico:

### 1. Cambiar Entidades
- Modifica entidades en `CORE/Domain/Entities/`
- Mantén la herencia de `AuditableEntity` para auditoría automática
- Actualiza las migraciones con `dotnet ef migrations add`

### 2. Actualizar DTOs
- Modifica DTOs en `CORE/Application/DTOs/`
- Mantén consistencia con las entidades

### 3. Modificar Commands/Queries
- Actualiza Commands/Queries en `CORE/Application/Features/`
- Sigue el patrón CQRS establecido

### 4. Adaptar Controllers
- Modifica Controllers en `API/Controllers/`
- Mantén la autorización `[Authorize]` donde sea necesario

### 5. Personalizar Frontend
- Adapta páginas en `WEB/Pages/`
- Modifica servicios en `WEB/Services/`
- Personaliza componentes en `WEB/Components/`

### Configuraciones Importantes

#### JWT Settings
```json
{
  "JwtSettings": {
    "SecretKey": "Tu_Clave_Secreta_Aqui",
    "Issuer": "tu-sistema",
    "Audience": "tu-sistema",
    "DurationInHours": 8
  }
}
```

#### CORS Settings
```json
{
  "CorsSettings": {
    "AllowedOrigins": [
      "http://localhost:5167",
      "https://tu-dominio.com"
    ]
  }
}
```

#### Email Settings (Para futuras funcionalidades)
```json
{
  "Email": {
    "Smtp": {
      "Host": "smtp.gmail.com",
      "Port": 587,
      "EnableSsl": true,
      "Username": "tu-email@gmail.com",
      "Password": "tu-password"
    },
    "FromEmail": "tu-email@gmail.com",
    "FromName": "Tu Sistema"
  }
}
```

## 📝 Próximos Pasos y Funcionalidades Avanzadas

### Funcionalidades Listas para Implementar

Con la base sólida establecida, puedes fácilmente agregar:

#### Backend
- [ ] **Paginación en consultas** (IQueryable ya disponible)
- [ ] **Filtros avanzados** (usando Claims de usuario)
- [ ] **Reportes con datos de auditoría**
- [ ] **Notificaciones por email** (servicio ya configurado)
- [ ] **Roles y permisos granulares** (usando IdsegPerfil)
- [ ] **Filtrado por sucursal** (usando IdsegSucursal)
- [ ] **Logging estructurado** (ILogger ya inyectado)
- [ ] **Caché distribuido**
- [ ] **Background Services** (carpeta ya creada)

#### Frontend
- [ ] **Componentes de paginación**
- [ ] **Filtros dinámicos**
- [ ] **Reportes interactivos**
- [ ] **Notificaciones en tiempo real**
- [ ] **Gestión de perfiles de usuario**
- [ ] **Dashboard personalizable**
- [ ] **Modo offline**

#### Testing
- [ ] **Tests unitarios** (estructura preparada)
- [ ] **Tests de integración**
- [ ] **Tests de API**
- [ ] **Tests de frontend**

### Documentación Adicional

El proyecto incluye documentación detallada:

- **[AUTENTICACION.md](AUTENTICACION.md)**: Sistema de autenticación completo
- **[AUDITORIA.md](AUDITORIA.md)**: Sistema de auditoría automática

## � Despliegue en Servidor Linux

### Configuración Inicial del Servidor

El proyecto incluye scripts automatizados para despliegue en servidores Linux con Nginx y systemd.

#### Prerrequisitos del Servidor
- Ubuntu/Debian Linux
- .NET 10.0 Runtime
- Nginx
- PostgreSQL
- Permisos sudo

#### Script de Configuración Inicial

Crea el archivo `create_new_system.sh` en tu servidor:

```bash
#!/bin/bash
# Script para crear deploy de nuevos sistemas .NET
# Uso: ./create_new_system.sh NOMBRE_SISTEMA TITULO_SISTEMA PUERTO_WEB PUERTO_API RUTA_PROYECTO

if [ $# -ne 5 ]; then
    echo "Uso: $0 NOMBRE_SISTEMA \"TITULO_SISTEMA\" PUERTO_WEB PUERTO_API RUTA_PROYECTO"
    echo "Ejemplo: $0 inventory \"Sistema de Inventario\" 6030 5030 /home/proyectos/inventory"
    exit 1
fi

SYSTEM_NAME=$1
SYSTEM_TITLE=$2
PORT_WEB=$3
PORT_API=$4
PROJECT_PATH=$5

echo "=== Configurando sistema completo: $SYSTEM_NAME ==="

# Verificar que el directorio del proyecto existe
if [ ! -d "$PROJECT_PATH" ]; then
    echo "❌ Error: Directorio del proyecto no encontrado: $PROJECT_PATH"
    exit 1
fi

# 1. CREAR CARPETAS DE DESPLIEGUE
echo "📁 Creando carpetas de despliegue..."
sudo mkdir -p "/var/www/dotnet/${SYSTEM_NAME}_web"
sudo mkdir -p "/var/www/dotnet/${SYSTEM_NAME}_api"
sudo chown -R debian:debian "/var/www/dotnet/${SYSTEM_NAME}_web"
sudo chown -R debian:debian "/var/www/dotnet/${SYSTEM_NAME}_api"

# 2. CREAR SERVICIOS SYSTEMD
echo "⚙️ Creando servicios systemd..."

# Servicio Web
sudo tee "/etc/systemd/system/${SYSTEM_NAME}-web.service" > /dev/null << EOF
[Unit]
Description=WEB $SYSTEM_TITLE
After=network.target nginx.service
Requires=nginx.service

[Service]
Type=oneshot
RemainAfterExit=yes
ExecStart=/bin/true
ExecReload=/usr/sbin/nginx -s reload

[Install]
WantedBy=multi-user.target
EOF

# Servicio API
sudo tee "/etc/systemd/system/${SYSTEM_NAME}-api.service" > /dev/null << EOF
[Unit]
Description=API $SYSTEM_TITLE

[Service]
WorkingDirectory=/var/www/dotnet/${SYSTEM_NAME}_api
ExecStart=/usr/bin/dotnet /var/www/dotnet/${SYSTEM_NAME}_api/API.dll --urls http://192.168.10.13:$PORT_API
Restart=always
RestartSec=10
KillSignal=SIGINT
SyslogIdentifier=${SYSTEM_NAME}-api
User=debian
Environment=ASPNETCORE_ENVIRONMENT=Production
Environment=DOTNET_PRINT_TELEMETRY_MESSAGE=false

[Install]
WantedBy=multi-user.target
EOF

# Recargar systemd
sudo systemctl daemon-reload
sudo systemctl enable "${SYSTEM_NAME}-web.service"
sudo systemctl enable "${SYSTEM_NAME}-api.service"

# 3. CREAR CONFIGURACIÓN NGINX
echo "🌐 Creando configuración nginx..."

# Crear configuración nginx básica
sudo tee "/etc/nginx/sites-available/${SYSTEM_NAME}-system" > /dev/null << EOF
# Configuración para $SYSTEM_TITLE
server {
    listen 80;
    server_name _;

    # Web Blazor
    location /$SYSTEM_NAME/ {
        proxy_pass http://127.0.0.1:$PORT_WEB/;
        proxy_http_version 1.1;
        proxy_set_header Upgrade \$http_upgrade;
        proxy_set_header Connection keep-alive;
        proxy_set_header Host \$host;
        proxy_cache_bypass \$http_upgrade;
        proxy_set_header X-Forwarded-For \$proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto \$scheme;
    }

    # API
    location /$SYSTEM_NAME-api/ {
        proxy_pass http://127.0.0.1:$PORT_API/;
        proxy_http_version 1.1;
        proxy_set_header Upgrade \$http_upgrade;
        proxy_set_header Connection keep-alive;
        proxy_set_header Host \$host;
        proxy_cache_bypass \$http_upgrade;
        proxy_set_header X-Forwarded-For \$proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto \$scheme;
    }
}
EOF

sudo ln -sf "/etc/nginx/sites-available/${SYSTEM_NAME}-system" "/etc/nginx/sites-enabled/"
sudo nginx -t && sudo systemctl reload nginx

# 4. CREAR SCRIPT DE DEPLOY PERSONALIZADO
echo "📜 Creando script de deploy..."
# [El script completo se genera aquí - ver código completo en el repositorio]

echo "✅ ¡Sistema $SYSTEM_NAME configurado completamente!"
```

### Uso del Script de Configuración

```bash
# Hacer ejecutable
chmod +x create_new_system.sh

# Ejecutar (ejemplo)
sudo ./create_new_system.sh miapp "Mi Aplicación" 6030 5030 /home/proyectos/miapp
```

### Script de Deploy Automático

El script de configuración genera automáticamente un script de deploy personalizado (`deploy_miapp.sh`) que incluye:

#### Características del Deploy
- ✅ **Actualización automática desde Git**
- ✅ **Compilación y publicación de API y Web**
- ✅ **Gestión de servicios systemd**
- ✅ **Verificación de conectividad**
- ✅ **Logs coloridos y informativos**
- ✅ **Rollback automático en caso de error**

#### Ejemplo de Uso del Deploy

```bash
# Navegar al directorio del proyecto
cd /home/proyectos/miapp

# Ejecutar deploy
./deploy_miapp.sh
```

### Configuración Adicional

#### 1. Configurar URL de API en el Frontend

Edita `WEB/wwwroot/appsettings.json`:

```json
{
  "ApiBaseUrl": "http://192.168.10.13:5030/"
}
```

**Importante**: Cambia la IP y puerto según tu configuración del servidor.

#### 2. Configurar Cadenas de Conexión para Producción

Edita `API/appsettings.json` para producción:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=tu-servidor-prod;Port=5432;Database=TU_DB_PROD;Username=tu-usuario;Password=tu-password",
    "SecurityConnection": "Host=tu-servidor-prod;Database=TU_DB_SEGURIDAD_PROD;Username=tu-usuario;Password=tu-password"
  },
  "JwtSettings": {
    "SecretKey": "Tu_Clave_Secreta_Produccion_Minimo_32_Caracteres",
    "Issuer": "tu-sistema-prod",
    "Audience": "tu-sistema-prod",
    "DurationInHours": 8
  }
}
```

### Monitoreo y Gestión

#### Comandos Útiles

```bash
# Ver estado de servicios
sudo systemctl status miapp-web.service miapp-api.service

# Ver logs en tiempo real
sudo journalctl -u miapp-api.service -f
sudo journalctl -u miapp-web.service -f

# Reiniciar servicios
sudo systemctl restart miapp-api.service
sudo systemctl restart miapp-web.service

# Verificar configuración nginx
sudo nginx -t
sudo systemctl reload nginx
```

#### URLs de Acceso

Después del deploy, tu aplicación estará disponible en:

- **Web (ruta unificada)**: `http://tu-servidor/miapp/`
- **API (ruta unificada)**: `http://tu-servidor/miapp-api/`
- **Web (puerto directo)**: `http://tu-servidor:6030/`
- **API (puerto directo)**: `http://tu-servidor:5030/`

### Troubleshooting del Deploy

#### Problemas Comunes

**Error: Puerto ya en uso**
```bash
# Verificar qué proceso usa el puerto
sudo netstat -tlnp | grep :5030
sudo systemctl stop servicio-conflictivo
```

**Error: Permisos de archivos**
```bash
# Corregir permisos
sudo chown -R debian:debian /var/www/dotnet/miapp_*
sudo chmod +x /var/www/dotnet/miapp_api/API.dll
```

**Error: Nginx no puede conectar**
```bash
# Verificar configuración
sudo nginx -t
sudo systemctl reload nginx

# Verificar que la API responde
curl http://localhost:5030/api/auth/health
```

## 🚨 Troubleshooting

### Problemas Comunes

#### 1. Error de Autenticación
```
401 Unauthorized
```
**Solución**:
- Verificar que el usuario existe en `seg_usuario`
- Verificar que `estado = true`
- Usar `/api/test/md5/{password}` para generar hash correcto

#### 2. Error de Conexión a Base de Datos
```
Npgsql.NpgsqlException: Connection refused
```
**Solución**:
- Verificar cadenas de conexión en `appsettings.json`
- Verificar acceso a ambas bases de datos
- Verificar que PostgreSQL está ejecutándose

#### 3. Error de CORS
```
Access to fetch at 'http://localhost:5127' from origin 'http://localhost:5167' has been blocked by CORS policy
```
**Solución**:
- Verificar configuración CORS en `appsettings.json`
- Verificar que el frontend usa la URL correcta

#### 4. Error de Migración
```
Unable to create an object of type 'ApplicationDbContext'
```
**Solución**:
```bash
cd API
dotnet ef database update --context ApplicationDbContext
# O con PowerShell: m-up
```

#### 5. Funciones de PowerShell no Reconocidas
```
m-add : The term 'm-add' is not recognized
```
**Solución**:
```powershell
# Verificar si el profile existe
Test-Path $PROFILE

# Recargar el profile
. $PROFILE

# Si no funciona, verificar la política de ejecución
Get-ExecutionPolicy
Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser
```

### Logs Útiles

El sistema registra información detallada. Revisar logs para:
- Intentos de login fallidos
- Errores de conexión a base de datos
- Problemas de generación de tokens
- Errores de auditoría

### Comandos de Diagnóstico

```bash
# Verificar compilación
dotnet build base_dotnet10.sln

# Verificar migraciones
dotnet ef migrations list --project API

# Ejecutar con logs detallados
dotnet run --project API --verbosity detailed
```

## 🤝 Contribución

Este es un proyecto empresarial base. Para contribuir:

1. **Fork el proyecto**
2. **Crear una rama para tu feature** (`git checkout -b feature/AmazingFeature`)
3. **Commit tus cambios** (`git commit -m 'Add some AmazingFeature'`)
4. **Push a la rama** (`git push origin feature/AmazingFeature`)
5. **Abrir un Pull Request**

### Estándares de Código

- Seguir patrones Clean Architecture establecidos
- Mantener CQRS para nuevas funcionalidades
- Incluir auditoría automática en nuevas entidades
- Documentar endpoints de API
- Incluir validaciones apropiadas

## 📄 Licencia

Este proyecto es de código abierto y está disponible bajo la licencia MIT.

---

## 📞 Soporte

Para soporte técnico o preguntas sobre implementación:

1. **Revisar documentación**: [AUTENTICACION.md](AUTENTICACION.md) y [AUDITORIA.md](AUDITORIA.md)
2. **Usar endpoints de prueba**: `/api/test/*` para diagnóstico
3. **Verificar logs**: Revisar logs de aplicación para errores detallados
4. **Crear issue**: Documentar el problema con pasos para reproducir

**¡El sistema está listo para producción con autenticación segura, auditoría automática y arquitectura escalable!**

## 👨‍💻 Créditos

**Desarrollado por:**
- **CRISTIAN MAMANI CARDOZO** -  Desarrollador 

Este proyecto base fue diseñado y desarrollado con el objetivo de proporcionar una base sólida y escalable para proyectos empresariales utilizando las mejores prácticas de Clean Architecture y .NET 10.