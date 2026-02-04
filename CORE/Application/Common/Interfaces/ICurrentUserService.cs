using Application.DTOs;

namespace Application.Common.Interfaces;

public interface ICurrentUserService
{
    string? GetCurrentUser();
    int? GetCurrentUserId();
    int? GetCurrentUserPerfil();
    int? GetCurrentUserSucursal();
    int? GetCurrentUserPersona();
    CurrentUserDto? GetCurrentUserInfo();
}