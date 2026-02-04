using MediatR;
using Microsoft.EntityFrameworkCore;
using Application.Common.Interfaces;
using Application.DTOs;
using Domain.Entities.Sisub;

namespace Application.Features.Empleados.Commands;

public record CreateEmpleadoCommand(
    string Nombres,
    string Apellidos,
    string Ci,
    string? Email,
    string? Telefono,
    DateTime FechaIngreso,
    decimal Salario,
    string Cargo,
    int EmpleadorId
) : IRequest<EmpleadoDto?>;

public class CreateEmpleadoHandler : IRequestHandler<CreateEmpleadoCommand, EmpleadoDto?>
{
    private readonly IApplicationDbContext _context;

    public CreateEmpleadoHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<EmpleadoDto?> Handle(CreateEmpleadoCommand request, CancellationToken ct)
    {
        try
        {
            // Validar que exista el empleador
            var empleador = await _context.Empleadores
                .FirstOrDefaultAsync(e => e.Id == request.EmpleadorId && e.Estado, ct);

            if (empleador == null)
                return null; // Empleador no existe

            // Validar que no exista un empleado con el mismo CI
            var existeEmpleado = await _context.Empleados
                .AnyAsync(e => e.Ci == request.Ci, ct);

            if (existeEmpleado)
                return null; // CI ya existe

            var empleado = new Empleado
            {
                Nombres = request.Nombres,
                Apellidos = request.Apellidos,
                Ci = request.Ci,
                Email = request.Email,
                Telefono = request.Telefono,
                FechaIngreso = request.FechaIngreso,
                Salario = request.Salario,
                Cargo = request.Cargo,
                EmpleadorId = request.EmpleadorId,
                Estado = true
            };

            _context.Empleados.Add(empleado);
            await _context.SaveChangesAsync(ct);

            return new EmpleadoDto
            {
                Id = empleado.Id,
                Nombres = empleado.Nombres,
                Apellidos = empleado.Apellidos,
                Ci = empleado.Ci,
                Email = empleado.Email,
                Telefono = empleado.Telefono,
                FechaIngreso = empleado.FechaIngreso,
                Salario = empleado.Salario,
                Cargo = empleado.Cargo,
                Estado = empleado.Estado,
                EmpleadorId = empleado.EmpleadorId,
                EmpleadorRazonSocial = empleador.RazonSocial
            };
        }
        catch (Exception)
        {
            return null;
        }
    }
}