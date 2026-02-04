namespace Application.DTOs;

public record AuthResponseDto(
    string Username,
    string Token,
    DateTime Expiracion
);