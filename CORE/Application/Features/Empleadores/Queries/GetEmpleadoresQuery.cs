using MediatR;
using Microsoft.EntityFrameworkCore;
using Application.Common.Interfaces;
using Application.DTOs;

namespace Application.Features.Empleadores.Queries;

public record GetEmpleadoresQuery() : IRequest<List<EmpleadorDto>>;

public class GetEmpleadoresHandler : IRequestHandler<GetEmpleadoresQuery, List<EmpleadorDto>>
{
    private readonly IApplicationDbContext _context;

    public GetEmpleadoresHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<EmpleadorDto>> Handle(GetEmpleadoresQuery request, CancellationToken ct)
    {
        try
        {
            var empleadores = await _context.Empleadores
                .Where(e => e.Estado)
                .Select(e => new EmpleadorDto
                {
                    Id = e.Id,
                    RazonSocial = e.RazonSocial,
                    Nit = e.Nit,
                    Email = e.Email,
                    Telefono = e.Telefono,
                    Direccion = e.Direccion,
                    Estado = e.Estado,
                    FechaCreacion = e.fecha_creacion,
                    TotalEmpleados = e.Empleados.Count(emp => emp.Estado)
                })
                .OrderBy(e => e.RazonSocial)
                .ToListAsync(ct);

            return empleadores;
        }
        catch (Exception)
        {
            return new List<EmpleadorDto>();
        }
    }
}