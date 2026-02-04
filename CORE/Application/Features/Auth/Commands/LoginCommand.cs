using MediatR;
using Microsoft.EntityFrameworkCore;
using Application.Common.Interfaces;
using Application.DTOs;
using Application.Common.Utilities;

namespace Application.Features.Auth.Commands;

public record LoginCommand(string Username, string Password) : IRequest<AuthResponseDto?>;

public class LoginHandler : IRequestHandler<LoginCommand, AuthResponseDto?>
{
    private readonly ISecurityDbContext _securityContext;
    private readonly IJwtProvider _jwtProvider;

    public LoginHandler(ISecurityDbContext securityContext, IJwtProvider jwtProvider)
    {
        _securityContext = securityContext;
        _jwtProvider = jwtProvider;
    }

    public async Task<AuthResponseDto?> Handle(LoginCommand request, CancellationToken ct)
    {
        try
        {
            // Validar entrada
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            {
                return null;
            }

            // Generar hash MD5 de la contraseña
            var passwordHash = CryptoHelper.MD5Hash(request.Password);

            // Buscar usuario en la base de datos de seguridad
            var usuario = await _securityContext.SegUsuarios
                .FirstOrDefaultAsync(u => u.Usuario.ToUpper() == request.Username.ToUpper() 
                                       && u.Password == passwordHash 
                                       && u.Estado == true, ct);

            if (usuario == null) 
                return null; // Retorna null si las credenciales fallan

            // Generar el Token JWT usando el servicio de Infrastructure con información completa
            var token = _jwtProvider.Generate(usuario);

            // Devolver la respuesta
            return new AuthResponseDto(
                usuario.Usuario,
                token,
                DateTime.Now.AddHours(8)
            );
        }
        catch (Exception)
        {
            // Log del error pero no exponer detalles al cliente
            // El controlador manejará el error
            return null;
        }
    }
}