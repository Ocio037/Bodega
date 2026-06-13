using System.ComponentModel.DataAnnotations.Schema;

public class MiembroGrupo
{
    public int ID_Grupo { get; set; }
    [ForeignKey("ID_Grupo")]
    public GrupoChat Grupo { get; set; } = null!;

    public int ID_Usuario { get; set; }
    [ForeignKey("ID_Usuario")]
    public Usuario Usuario { get; set; } = null!;
}
