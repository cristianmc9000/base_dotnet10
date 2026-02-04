using MediatR;
using Microsoft.EntityFrameworkCore;
using Application.Common.Interfaces;
using Application.DTOs;
using Domain.Entities.Sisub;

namespace Application.Features.Empleadores.Commands;

public record CreateEmpleadorCommand(
    string RazonSocial,
    string Nit,
    string? Email,
    string? Telefono,
    string? Direccion
) : IRequest<EmpleadorDto?>;

public class CreateEmpleadorHandler : IRequestHandler<CreateEmpleadorCommand, EmpleadorDto?>
{
    private readonly IApplicationDbContext _context;

    public CreateEmpleadorHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<EmpleadorDto?> Handle(CreateEmpleadorCommand request, CancellationToken ct)
    {
        try
        {
            // Validar que no exista un empleador con el mismo NIT
            var existeEmpleador = await _context.Empleadores
                .AnyAsync(e => e.Nit == request.Nit, ct);

            if (existeEmpleador)
                return null; // NIT ya existe

            var empleador = new Empleador
            {
                RazonSocial = request.RazonSocial,
                Nit = request.Nit,
                Email = request.Email,
                Telefono = request.Telefono,
                Direccion = request.Direccion,
                Estado = true
            };

            _context.Empleadores.Add(empleador);
            await _context.SaveChangesAsync(ct);

            return new EmpleadorDto
            {
                Id = empleador.Id,
                RazonSocial = empleador.RazonSocial,
                Nit = empleador.Nit,
                Email = empleador.Email,
                Telefono = empleador.Telefono,
                Direccion = empleador.Direccion,
                Estado = empleador.Estado,
                FechaCreacion = empleador.fecha_creacion,
                TotalEmpleados = 0
            };
        }
        catch (Exception)
        {
            return null;
        }
    }
}