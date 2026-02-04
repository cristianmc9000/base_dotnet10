namespace Application.DTOs;

public class CurrentUserDto
{
    public int IdsegUsuario { get; set; }
    public int IdsegPerfil { get; set; }
    public int IdsegSucursal { get; set; }
    public int IdsegPersona { get; set; }
    public string Usuario { get; set; } = string.Empty;
    public string? Cargo { get; set; }
    public bool Estado { get; set; }
}