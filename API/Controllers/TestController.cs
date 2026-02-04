using Microsoft.AspNetCore.Mvc;
using Application.Common.Utilities;
using Microsoft.AspNetCore.Authorization;
using Application.Common.Interfaces;
using Domain.Entities.Sisub;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public TestController(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }
    /// <summary>
    /// Endpoint de prueba para verificar la auditoría de usuarios
    /// </summary>
    /// <returns>Información del usuario actual y prueba de auditoría</returns>
    [HttpPost("audit-test")]
    [Authorize]
    public async Task<IActionResult> TestAudit(CancellationToken cancellationToken = default)
    {
        try
        {
            var currentUser = _currentUserService.GetCurrentUser();
            
            // Crear un empleador de prueba para verificar la auditoría
            var testEmpleador = new Empleador
            {
                RazonSocial = "Empresa Test Auditoría",
                Nit = $"TEST{DateTime.Now.Ticks}",
                Email = "test@audit.com",
                Telefono = "123456789",
                Direccion = "Dirección de prueba",
                Estado = true
            };

            _context.Empleadores.Add(testEmpleador);
            await _context.SaveChangesAsync(cancellationToken);

            // Modificar el empleador para probar la auditoría de modificación
            testEmpleador.RazonSocial = "Empresa Test Auditoría MODIFICADA";
            await _context.SaveChangesAsync(cancellationToken);

            return Ok(new
            {
                currentUser = currentUser,
                testEmpleador = new
                {
                    testEmpleador.Id,
                    testEmpleador.RazonSocial,
                    testEmpleador.Nit,
                    testEmpleador.usuario_creacion,
                    testEmpleador.fecha_creacion,
                    testEmpleador.usuario_modificacion,
                    testEmpleador.fecha_modificacion
                },
                message = "Prueba de auditoría completada exitosamente",
                timestamp = DateTime.Now
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new 
            { 
                message = "Error en la prueba de auditoría", 
                error = ex.Message,
                timestamp = DateTime.Now
            });
        }
    }

    /// <summary>
    /// Endpoint para obtener información completa del usuario actual
    /// </summary>
    /// <returns>Información completa del usuario autenticado</returns>
    [HttpGet("current-user")]
    [Authorize]
    public IActionResult GetCurrentUser()
    {
        var currentUser = _currentUserService.GetCurrentUser();
        var currentUserInfo = _currentUserService.GetCurrentUserInfo();
        var claims = User.Claims.Select(c => new { c.Type, c.Value }).ToList();
        
        return Ok(new
        {
            currentUser = currentUser,
            currentUserInfo = currentUserInfo,
            individualClaims = new
            {
                userId = _currentUserService.GetCurrentUserId(),
                perfil = _currentUserService.GetCurrentUserPerfil(),
                sucursal = _currentUserService.GetCurrentUserSucursal(),
                persona = _currentUserService.GetCurrentUserPersona()
            },
            isAuthenticated = User.Identity?.IsAuthenticated ?? false,
            authType = User.Identity?.AuthenticationType,
            allClaims = claims,
            timestamp = DateTime.Now
        });
    }

    /// <summary>
    /// Endpoint de ejemplo que demuestra el uso de datos del usuario para filtros
    /// </summary>
    /// <returns>Información filtrada por sucursal del usuario</returns>
    [HttpGet("user-context-example")]
    [Authorize]
    public async Task<IActionResult> UserContextExample(CancellationToken cancellationToken = default)
    {
        try
        {
            var userInfo = _currentUserService.GetCurrentUserInfo();
            
            if (userInfo == null)
            {
                return Unauthorized(new { message = "Usuario no autenticado" });
            }

            // Ejemplo: Filtrar empleadores por sucursal del usuario
            var empleadoresPorSucursal = await _context.Empleadores
                .Where(e => e.Estado == true)
                // En un caso real, podrías filtrar por sucursal si tuvieras esa relación
                // .Where(e => e.IdSucursal == userInfo.IdsegSucursal)
                .Take(5) // Limitar para el ejemplo
                .Select(e => new
                {
                    e.Id,
                    e.RazonSocial,
                    e.Nit,
                    e.usuario_creacion,
                    e.fecha_creacion
                })
                .ToListAsync(cancellationToken);

            return Ok(new
            {
                userContext = new
                {
                    usuario = userInfo.Usuario,
                    userId = userInfo.IdsegUsuario,
                    perfilId = userInfo.IdsegPerfil,
                    sucursalId = userInfo.IdsegSucursal,
                    personaId = userInfo.IdsegPersona,
                    cargo = userInfo.Cargo
                },
                filteredData = empleadoresPorSucursal,
                message = $"Datos filtrados para usuario {userInfo.Usuario} de sucursal {userInfo.IdsegSucursal}",
                timestamp = DateTime.Now
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new 
            { 
                message = "Error al obtener datos con contexto de usuario", 
                error = ex.Message,
                timestamp = DateTime.Now
            });
        }
    }
    [HttpGet("md5/{password}")]
    [AllowAnonymous]
    public IActionResult GetMD5Hash(string password)
    {
        if (string.IsNullOrEmpty(password))
        {
            return BadRequest(new { message = "La contraseña no puede estar vacía" });
        }

        var hash = CryptoHelper.MD5Hash(password);
        
        return Ok(new
        {
            password = password,
            md5Hash = hash,
            timestamp = DateTime.Now
        });
    }

    /// <summary>
    /// Endpoint de prueba para verificar hash MD5
    /// </summary>
    /// <param name="password">Contraseña en texto plano</param>
    /// <param name="hash">Hash MD5 a verificar</param>
    /// <returns>Resultado de la verificación</returns>
    [HttpPost("verify-md5")]
    [AllowAnonymous]
    public IActionResult VerifyMD5Hash([FromBody] VerifyMD5Request request)
    {
        if (string.IsNullOrEmpty(request.Password) || string.IsNullOrEmpty(request.Hash))
        {
            return BadRequest(new { message = "Password y hash son requeridos" });
        }

        var isValid = CryptoHelper.VerifyMD5Hash(request.Password, request.Hash);
        
        return Ok(new
        {
            password = request.Password,
            hash = request.Hash,
            isValid = isValid,
            timestamp = DateTime.Now
        });
    }
}

public class VerifyMD5Request
{
    public string Password { get; set; } = string.Empty;
    public string Hash { get; set; } = string.Empty;
}