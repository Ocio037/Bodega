using System.ComponentModel.DataAnnotations.Schema;

public class BloqueoUsuario
{
    public int ID_Bloqueador { get; set; }
    [ForeignKey("ID_Bloqueador")]
    public Usuario Bloqueador { get; set; } = null!;

    public int ID_Bloqueado { get; set; }
    [ForeignKey("ID_Bloqueado")]
    public Usuario Bloqueado { get; set; } = null!;
}
