using Domain.Entities.Seguridad;

namespace Application.Common.Interfaces;

public interface IJwtProvider
{
    string Generate(string username);
    string Generate(SegUsuario usuario);
}