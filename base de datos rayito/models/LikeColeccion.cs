using System.ComponentModel.DataAnnotations.Schema;

public class LikeColeccion
{
    public int ID_Usuario { get; set; }
    [ForeignKey("ID_Usuario")]
    public Usuario Usuario { get; set; } = null!;

    public int ID_Coleccion { get; set; }
    [ForeignKey("ID_Coleccion")]
    public Coleccion Coleccion { get; set; } = null!;
}
