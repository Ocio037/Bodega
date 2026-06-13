using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class GrupoChat
{
    [Key]
    public int ID_Grupo { get; set; }

    public int ID_Creador { get; set; } // Administrador único
    [ForeignKey("ID_Creador")]
    public Usuario Creador { get; set; } = null!;

    [Required]
    [MaxLength(150)]
    public string Nombre_Grupo { get; set; } = string.Empty;

    public string Foto_Grupo { get; set; } = string.Empty;
}
