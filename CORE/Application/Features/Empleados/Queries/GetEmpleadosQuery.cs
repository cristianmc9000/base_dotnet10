using MediatR;
using Microsoft.EntityFrameworkCore;
using Application.Common.Interfaces;
using Application.DTOs;

namespace Application.Features.Empleados.Queries;

public record GetEmpleadosQuery(int? EmpleadorId = null) : IRequest<List<EmpleadoDto>>;

public class GetEmpleadosHandler : IRequestHandler<GetEmpleadosQuery, List<EmpleadoDto>>
{
    private readonly IApplicationDbContext _context;

    public GetEmpleadosHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<EmpleadoDto>> Handle(GetEmpleadosQuery request, CancellationToken ct)
    {
        try
        {
            var query = _context.Empleados
                .Include(e => e.Empleador)
                .Where(e => e.Estado);

            // Filtrar por empleador si se especifica
            if (request.EmpleadorId.HasValue)
            {
                query = query.Where(e => e.EmpleadorId == request.EmpleadorId.Value);
            }

            var empleados = await query
                .Select(e => new EmpleadoDto
                {
                    Id = e.Id,
                    Nombres = e.Nombres,
                    Apellidos = e.Apellidos,
                    Ci = e.Ci,
                    Email = e.Email,
                    Telefono = e.Telefono,
                    FechaIngreso = e.FechaIngreso,
                    Salario = e.Salario,
                    Cargo = e.Cargo,
                    Estado = e.Estado,
                    EmpleadorId = e.EmpleadorId,
                    EmpleadorRazonSocial = e.Empleador.RazonSocial
                })
                .OrderBy(e => e.Apellidos)
                .ThenBy(e => e.Nombres)
                .ToListAsync(ct);

            return empleados;
        }
        catch (Exception)
        {
            return new List<EmpleadoDto>();
        }
    }
}