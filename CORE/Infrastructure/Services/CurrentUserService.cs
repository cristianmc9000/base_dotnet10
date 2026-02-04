using Application.Common.Interfaces;
using Application.DTOs;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Infrastructure.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string? GetCurrentUser()
    {
        var user = _httpContextAccessor.HttpContext?.User;
        
        if (user?.Identity?.IsAuthenticated == true)
        {
            // Intentar obtener el nombre de usuario desde diferentes claims
            return user.FindFirst(ClaimTypes.Name)?.Value ??
                   user.FindFirst(ClaimTypes.NameIdentifier)?.Value ??
                   user.FindFirst("username")?.Value ??
                   user.FindFirst("unique_name")?.Value ??
                   user.FindFirst("sub")?.Value ??
                   user.Identity.Name;
        }

        return "Sistema"; // Usuario por defecto cuando no hay sesión
    }

    public int? GetCurrentUserId()
    {
        var user = _httpContextAccessor.HttpContext?.User;
        
        if (user?.Identity?.IsAuthenticated == true)
        {
            var userIdClaim = user.FindFirst("idseg_usuario")?.Value;
            if (int.TryParse(userIdClaim, out int userId))
            {
                return userId;
            }
        }

        return null;
    }

    public int? GetCurrentUserPerfil()
    {
        var user = _httpContextAccessor.HttpContext?.User;
        
        if (user?.Identity?.IsAuthenticated == true)
        {
            var perfilClaim = user.FindFirst("idseg_perfil")?.Value;
            if (int.TryParse(perfilClaim, out int perfil))
            {
                return perfil;
            }
        }

        return null;
    }

    public int? GetCurrentUserSucursal()
    {
        var user = _httpContextAccessor.HttpContext?.User;
        
        if (user?.Identity?.IsAuthenticated == true)
        {
            var sucursalClaim = user.FindFirst("idseg_sucursal")?.Value;
            if (int.TryParse(sucursalClaim, out int sucursal))
            {
                return sucursal;
            }
        }

        return null;
    }

    public int? GetCurrentUserPersona()
    {
        var user = _httpContextAccessor.HttpContext?.User;
        
        if (user?.Identity?.IsAuthenticated == true)
        {
            var personaClaim = user.FindFirst("idseg_persona")?.Value;
            if (int.TryParse(personaClaim, out int persona))
            {
                return persona;
            }
        }

        return null;
    }

    public CurrentUserDto? GetCurrentUserInfo()
    {
        var user = _httpContextAccessor.HttpContext?.User;
        
        if (user?.Identity?.IsAuthenticated != true)
        {
            return null;
        }

        var userInfo = new CurrentUserDto
        {
            Usuario = GetCurrentUser() ?? "Sistema"
        };

        // Obtener IDs
        if (int.TryParse(user.FindFirst("idseg_usuario")?.Value, out int userId))
            userInfo.IdsegUsuario = userId;

        if (int.TryParse(user.FindFirst("idseg_perfil")?.Value, out int perfil))
            userInfo.IdsegPerfil = perfil;

        if (int.TryParse(user.FindFirst("idseg_sucursal")?.Value, out int sucursal))
            userInfo.IdsegSucursal = sucursal;

        if (int.TryParse(user.FindFirst("idseg_persona")?.Value, out int persona))
            userInfo.IdsegPersona = persona;

        // Obtener otros datos
        userInfo.Cargo = user.FindFirst("cargo")?.Value;
        
        if (bool.TryParse(user.FindFirst("estado")?.Value, out bool estado))
            userInfo.Estado = estado;

        return userInfo;
    }
}