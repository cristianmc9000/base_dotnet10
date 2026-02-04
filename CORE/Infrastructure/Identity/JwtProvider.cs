using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Application.Common.Interfaces;
using Microsoft.Extensions.Options;
using Application.Common.Settings;
using Microsoft.Extensions.Logging;
using Domain.Entities.Seguridad;

namespace Infrastructure.Identity;

public class JwtProvider : IJwtProvider
{
    private readonly JwtSettings _settings;
    private readonly ILogger<JwtProvider> _logger;

    public JwtProvider(IOptions<JwtSettings> options, ILogger<JwtProvider> logger)
    {
        _settings = options.Value;
        _logger = logger;
    }

    public string Generate(string username)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.SecretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var expirationTime = DateTime.Now.AddHours(_settings.DurationInHours);
        
        var token = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: new[] { 
                new Claim(JwtRegisteredClaimNames.Sub, username),
                new Claim(JwtRegisteredClaimNames.UniqueName, username),
                new Claim(JwtRegisteredClaimNames.Iat, 
                    new DateTimeOffset(DateTime.UtcNow).ToUnixTimeSeconds().ToString(), 
                    ClaimValueTypes.Integer64)
            },
            expires: expirationTime,
            signingCredentials: creds
        );

        _logger.LogInformation("Generando JWT para usuario: {Username}, Duración: {DurationHours} horas, Expira: {ExpirationTime}", 
            username, _settings.DurationInHours, expirationTime);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string Generate(SegUsuario usuario)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.SecretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var expirationTime = DateTime.Now.AddHours(_settings.DurationInHours);
        
        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, usuario.Usuario),
            new Claim(JwtRegisteredClaimNames.UniqueName, usuario.Usuario),
            new Claim("idseg_usuario", usuario.IdsegUsuario.ToString()),
            new Claim("idseg_perfil", usuario.IdsegPerfil.ToString()),
            new Claim("idseg_sucursal", usuario.IdsegSucursal.ToString()),
            new Claim("idseg_persona", usuario.IdsegPersona.ToString()),
            new Claim("cargo", usuario.Cargo ?? string.Empty),
            new Claim("estado", usuario.Estado.ToString()),
            new Claim(JwtRegisteredClaimNames.Iat, 
                new DateTimeOffset(DateTime.UtcNow).ToUnixTimeSeconds().ToString(), 
                ClaimValueTypes.Integer64)
        };
        
        var token = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            expires: expirationTime,
            signingCredentials: creds
        );

        _logger.LogInformation("Generando JWT completo para usuario: {Username} (ID: {UserId}), Perfil: {Perfil}, Sucursal: {Sucursal}, Duración: {DurationHours} horas", 
            usuario.Usuario, usuario.IdsegUsuario, usuario.IdsegPerfil, usuario.IdsegSucursal, _settings.DurationInHours);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}