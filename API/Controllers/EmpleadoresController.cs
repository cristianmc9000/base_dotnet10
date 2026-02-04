using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Application.Features.Empleadores.Commands;
using Application.Features.Empleadores.Queries;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EmpleadoresController : ControllerBase
{
    private readonly IMediator _mediator;

    public EmpleadoresController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Obtiene la lista de todos los empleadores activos
    /// </summary>
    /// <returns>Lista de empleadores</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetEmpleadores()
    {
        try
        {
            var empleadores = await _mediator.Send(new GetEmpleadoresQuery());
            return Ok(empleadores);
        }
        catch (Exception ex)
        {
            var logger = HttpContext.RequestServices.GetRequiredService<ILogger<EmpleadoresController>>();
            logger.LogError(ex, "Error al obtener empleadores");
            return StatusCode(500, new { message = "Error interno del servidor" });
        }
    }

    /// <summary>
    /// Crea un nuevo empleador
    /// </summary>
    /// <param name="command">Datos del empleador a crear</param>
    /// <returns>Empleador creado</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CreateEmpleador([FromBody] CreateEmpleadorCommand command)
    {
        try
        {
            if (command == null || string.IsNullOrWhiteSpace(command.RazonSocial) || string.IsNullOrWhiteSpace(command.Nit))
            {
                return BadRequest(new { message = "Razón social y NIT son requeridos" });
            }

            var empleador = await _mediator.Send(command);
            
            if (empleador == null)
                return BadRequest(new { message = "No se pudo crear el empleador. Verifique que el NIT no esté duplicado." });

            return CreatedAtAction(nameof(GetEmpleadores), new { id = empleador.Id }, empleador);
        }
        catch (Exception ex)
        {
            var logger = HttpContext.RequestServices.GetRequiredService<ILogger<EmpleadoresController>>();
            logger.LogError(ex, "Error al crear empleador");
            return StatusCode(500, new { message = "Error interno del servidor" });
        }
    }

    /// <summary>
    /// Endpoint de prueba para verificar conectividad
    /// </summary>
    /// <returns>Estado del controlador</returns>
    [HttpGet("health")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult Health()
    {
        return Ok(new
        {
            controller = "EmpleadoresController",
            status = "OK",
            timestamp = DateTime.Now
        });
    }
}