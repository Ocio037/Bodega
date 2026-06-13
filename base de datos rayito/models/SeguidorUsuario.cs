using System.ComponentModel.DataAnnotations.Schema;

public class SeguidorUsuario
{
    public int ID_Seguidor { get; set; }
    [ForeignKey("ID_Seguidor")]
    public Usuario Seguidor { get; set; } = null!;

    public int ID_Seguido { get; set; }
    [ForeignKey("ID_Seguido")]
    public Usuario Seguido { get; set; } = null!;
}
