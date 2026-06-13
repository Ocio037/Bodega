using System.ComponentModel.DataAnnotations.Schema;

public class ColeccionTag
{
    public int ID_Coleccion { get; set; }
    [ForeignKey("ID_Coleccion")]
    public Coleccion Coleccion { get; set; } = null!;

    public int ID_Tag { get; set; }
    [ForeignKey("ID_Tag")]
    public Tag Tag { get; set; } = null!;
}
