using MediatR;
using Microsoft.AspNetCore.Mvc;
using Application.Features.Auth.Commands;
using Microsoft.Extensions.Options;
using Application.Common.Settings;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly JwtSettings _jwtSettings;

    public AuthController(IMediator mediator, IOptions<JwtSettings> jwtSettings)
    {
        _mediator = mediator;
        _jwtSettings = jwtSettings.Value;
    }

    /// <summary>
    /// Autentica un usuario y devuelve un token JWT
    /// </summary>
    /// <param name="command">Credenciales de login</param>
    /// <returns>Token JWT si las credenciales son válidas</returns>
    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Login([FromBody] LoginCommand command)
    {
        try
        {
            // Validar que el comando no sea nulo
            if (command == null || string.IsNullOrWhiteSpace(command.Username) || string.IsNullOrWhiteSpace(command.Password))
            {
                return BadRequest(new { message = "Usuario y contraseña son requeridos" });
            }

            var response = await _mediator.Send(command);
            
            if (response == null)
                return Unauthorized(new { message = "Usuario o contraseña incorrectos" });

            return Ok(response);
        }
        catch (Exception ex)
        {
            // Log del error para debugging
            var logger = HttpContext.RequestServices.GetRequiredService<ILogger<AuthController>>();
            logger.LogError(ex, "Error durante el proceso de login para usuario: {Username}", command?.Username);
            
            return StatusCode(500, new { message = "Error interno del servidor durante el login" });
        }
    }

    /// <summary>
    /// Obtiene la configuración JWT del servidor
    /// </summary>
    /// <returns>Configuración JWT</returns>
    [HttpGet("jwt-config")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult GetJwtConfig()
    {
        return Ok(new
        {
            DurationInHours = _jwtSettings.DurationInHours,
            Issuer = _jwtSettings.Issuer,
            Audience = _jwtSettings.Audience,
            ConfigLoadedAt = DateTime.Now
        });
    }

    /// <summary>
    /// Endpoint de prueba para verificar conectividad y CORS
    /// </summary>
    /// <returns>Estado de la API</returns>
    [HttpGet("health")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult Health()
    {
        return Ok(new
        {
            status = "healthy",
            timestamp = DateTime.UtcNow,
            version = "1.0.0",
            cors = "enabled"
        });
    }

    /// <summary>
    /// Endpoint OPTIONS para manejar preflight CORS
    /// </summary>
    [HttpOptions("login")]
    public IActionResult LoginOptions()
    {
        return Ok();
    }
}