using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Seguridad;

[Table("seg_usuario", Schema = "public")]
public class SegUsuario
{
    [Key]
    [Column("idseg_usuario")]
    public int IdsegUsuario { get; set; }

    [Column("idseg_perfil")]
    public int IdsegPerfil { get; set; }

    [Column("idseg_sucursal")]
    public int IdsegSucursal { get; set; }

    [Column("idseg_persona")]
    public int IdsegPersona { get; set; }

    [Required]
    [MaxLength(30)]
    [Column("usuario")]
    public string Usuario { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    [Column("password")]
    public string Password { get; set; } = string.Empty;

    [Column("estado")]
    public bool Estado { get; set; } = true;

    [MaxLength(40)]
    [Column("usuario_creacion")]
    public string? UsuarioCreacion { get; set; }

    [Column("fecha_creacion")]
    public DateTime? FechaCreacion { get; set; }

    [MaxLength(40)]
    [Column("usuario_modificacion")]
    public string? UsuarioModificacion { get; set; }

    [Column("fecha_modificacion")]
    public DateTime? FechaModificacion { get; set; }

    [MaxLength(150)]
    [Column("cargo")]
    public string? Cargo { get; set; }
}