using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class MensajeGrupo
{
    [Key]
    public int ID_Mensaje { get; set; }

    public int ID_Grupo { get; set; }
    [ForeignKey("ID_Grupo")]
    public GrupoChat Grupo { get; set; } = null!;

    public int ID_Usuario { get; set; }
    [ForeignKey("ID_Usuario")]
    public Usuario Remitente { get; set; } = null!;

    [Required]
    public string Contenido_Texto { get; set; } = string.Empty;

    public DateTime Fecha_Hora { get; set; }
}
