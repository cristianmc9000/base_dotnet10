using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Application.Features.Empleados.Commands;
using Application.Features.Empleados.Queries;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EmpleadosController : ControllerBase
{
    private readonly IMediator _mediator;

    public EmpleadosController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Obtiene la lista de empleados, opcionalmente filtrados por empleador
    /// </summary>
    /// <param name="empleadorId">ID del empleador para filtrar (opcional)</param>
    /// <returns>Lista de empleados</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetEmpleados([FromQuery] int? empleadorId = null)
    {
        try
        {
            var empleados = await _mediator.Send(new GetEmpleadosQuery(empleadorId));
            return Ok(empleados);
        }
        catch (Exception ex)
        {
            var logger = HttpContext.RequestServices.GetRequiredService<ILogger<EmpleadosController>>();
            logger.LogError(ex, "Error al obtener empleados");
            return StatusCode(500, new { message = "Error interno del servidor" });
        }
    }

    /// <summary>
    /// Crea un nuevo empleado
    /// </summary>
    /// <param name="command">Datos del empleado a crear</param>
    /// <returns>Empleado creado</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CreateEmpleado([FromBody] CreateEmpleadoCommand command)
    {
        try
        {
            if (command == null || string.IsNullOrWhiteSpace(command.Nombres) || 
                string.IsNullOrWhiteSpace(command.Apellidos) || string.IsNullOrWhiteSpace(command.Ci))
            {
                return BadRequest(new { message = "Nombres, apellidos y CI son requeridos" });
            }

            var empleado = await _mediator.Send(command);
            
            if (empleado == null)
                return BadRequest(new { message = "No se pudo crear el empleado. Verifique que el CI no esté duplicado y que el empleador exista." });

            return CreatedAtAction(nameof(GetEmpleados), new { id = empleado.Id }, empleado);
        }
        catch (Exception ex)
        {
            var logger = HttpContext.RequestServices.GetRequiredService<ILogger<EmpleadosController>>();
            logger.LogError(ex, "Error al crear empleado");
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
            controller = "EmpleadosController",
            status = "OK",
            timestamp = DateTime.Now
        });
    }
}