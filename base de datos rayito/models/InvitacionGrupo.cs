using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class InvitacionGrupo
{
    [Key]
    public int ID_Invitacion { get; set; }

    public int ID_Grupo { get; set; }
    [ForeignKey("ID_Grupo")]
    public GrupoChat Grupo { get; set; } = null!;

    public int ID_Usuario_Invitado { get; set; }
    [ForeignKey("ID_Usuario_Invitado")]
    public Usuario UsuarioInvitado { get; set; } = null!;

    [Required]
    public string Estado { get; set; } = string.Empty; // "Pendiente", "Aceptado", "Rechazado"
}
