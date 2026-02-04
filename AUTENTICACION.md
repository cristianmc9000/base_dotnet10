# Sistema de Autenticación con Base de Datos de Seguridad

Este documento explica cómo funciona el sistema de autenticación integrado con la base de datos de seguridad existente.

## 🔧 Configuración

### Cadenas de Conexión

El sistema utiliza **dos bases de datos**:

1. **DefaultConnection**: Base de datos principal para empleadores y empleados
2. **SecurityConnection**: Base de datos de seguridad para usuarios

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=192.168.10.56;Port=5432;Database=APPSUB;Username=appsub;Password=repli.789",
    "SecurityConnection": "Host=192.168.10.160;Database=APPSUB_SEGURIDAD;Username=appseguridadsub;Password=xyz.789; Command Timeout=0"
  }
}
```

## 🏗️ Arquitectura

### Entidades

**SegUsuario** (`seg_usuario` table):
```csharp
public class SegUsuario
{
    public int IdSegUsuario { get; set; }
    public int IdSegPerfil { get; set; }
    public int IdSegSucursal { get; set; }
    public int IdSegPersona { get; set; }
    public string Usuario { get; set; }
    public string Password { get; set; }  // Hash MD5
    public bool Estado { get; set; }
    public string? Cargo { get; set; }
    // ... campos de auditoría
}
```

### Contextos de Base de Datos

1. **ApplicationDbContext**: Para empleadores y empleados
2. **SecurityDbContext**: Para usuarios de seguridad

### Interfaces

- `IApplicationDbContext`: Acceso a datos principales
- `ISecurityDbContext`: Acceso a datos de seguridad

## 🔐 Proceso de Autenticación

### 1. Hash MD5

Las contraseñas se almacenan como hash MD5 en la base de datos:

```csharp
// Generar hash MD5
var passwordHash = CryptoHelper.MD5Hash("mi_password");

// Verificar hash MD5
var isValid = CryptoHelper.VerifyMD5Hash("mi_password", storedHash);
```

### 2. Flujo de Login

1. **Usuario envía credenciales** → `POST /api/auth/login`
2. **Sistema genera hash MD5** de la contraseña
3. **Busca en `seg_usuario`** con:
   - `usuario.ToUpper() == username.ToUpper()`
   - `password == MD5Hash(password)`
   - `estado == true`
4. **Si encuentra usuario** → Genera JWT token
5. **Retorna AuthResponseDto** con token y expiración

### 3. Estructura de la Consulta

```sql
SELECT * FROM public.seg_usuario 
WHERE UPPER(usuario) = UPPER(@username) 
  AND password = @passwordHash 
  AND estado = true
```

## 🧪 Endpoints de Prueba

### Generar Hash MD5
```http
GET /api/test/md5/{password}
```

**Ejemplo:**
```http
GET /api/test/md5/admin123
```

**Respuesta:**
```json
{
  "password": "admin123",
  "md5Hash": "0192023a7bbd73250516f069df18b500",
  "timestamp": "2026-01-28T10:30:00"
}
```

### Verificar Hash MD5
```http
POST /api/test/verify-md5
Content-Type: application/json

{
  "password": "admin123",
  "hash": "0192023a7bbd73250516f069df18b500"
}
```

**Respuesta:**
```json
{
  "password": "admin123",
  "hash": "0192023a7bbd73250516f069df18b500",
  "isValid": true,
  "timestamp": "2026-01-28T10:30:00"
}
```

## 🚀 Uso del Sistema

### 1. Preparar Usuario en Base de Datos

Para crear un usuario de prueba, ejecuta en la base de datos de seguridad:

```sql
INSERT INTO public.seg_usuario 
(idseg_perfil, idseg_sucursal, idseg_persona, usuario, password, estado, cargo, fecha_creacion)
VALUES 
(1, 1, 1, 'admin', '0192023a7bbd73250516f069df18b500', true, 'Administrador', NOW());
```

**Nota**: El hash `0192023a7bbd73250516f069df18b500` corresponde a la contraseña `admin123`.

### 2. Login desde el Frontend

El frontend envía las credenciales al endpoint `/api/auth/login`:

```json
{
  "username": "admin",
  "password": "admin123"
}
```

### 3. Respuesta Exitosa

```json
{
  "username": "admin",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiracion": "2026-01-28T18:30:00"
}
```

## 🔍 Troubleshooting

### Problemas Comunes

1. **Usuario no encontrado**:
   - Verificar que el usuario existe en `seg_usuario`
   - Verificar que `estado = true`
   - Verificar que el hash MD5 es correcto

2. **Error de conexión**:
   - Verificar cadenas de conexión
   - Verificar acceso a ambas bases de datos
   - Verificar que las tablas existen

3. **Hash MD5 incorrecto**:
   - Usar el endpoint `/api/test/md5/{password}` para generar el hash correcto
   - Verificar que no hay espacios extra en la contraseña

### Logs Útiles

El sistema registra información de autenticación. Revisar logs para:
- Intentos de login fallidos
- Errores de conexión a base de datos
- Problemas de generación de tokens

## 📝 Notas Importantes

1. **Seguridad**: Las contraseñas nunca se almacenan en texto plano
2. **Compatibilidad**: El sistema es compatible con el hash MD5 existente
3. **Separación**: Los datos de usuarios están separados de los datos de negocio
4. **JWT**: Los tokens tienen una duración configurable (8 horas por defecto)
5. **CORS**: Configurado para permitir acceso desde el frontend Blazor

## 🔄 Migración de Usuarios Existentes

Si tienes usuarios en el sistema anterior, puedes migrarlos ejecutando:

```sql
-- Ejemplo de migración desde tabla de usuarios anterior
INSERT INTO public.seg_usuario 
(idseg_perfil, idseg_sucursal, idseg_persona, usuario, password, estado, cargo, fecha_creacion)
SELECT 
  1 as idseg_perfil,
  1 as idseg_sucursal, 
  1 as idseg_persona,
  username as usuario,
  password as password,  -- Asumiendo que ya están hasheadas con MD5
  estado,
  'Usuario Migrado' as cargo,
  fecha_creacion
FROM usuarios_anterior;
```

## ✅ Verificación del Sistema

Para verificar que todo funciona correctamente:

1. **Compilar**: `dotnet build empleadores.sln`
2. **Ejecutar API**: `dotnet run` en carpeta API
3. **Probar hash MD5**: `GET /api/test/md5/admin123`
4. **Probar login**: `POST /api/auth/login` con credenciales válidas
5. **Verificar JWT**: El token debe ser válido y tener la duración correcta