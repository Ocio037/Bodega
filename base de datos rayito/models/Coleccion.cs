using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Coleccion
{
    [Key]
    public int ID_Coleccion { get; set; }

    public int ID_Usuario { get; set; }
    [ForeignKey("ID_Usuario")]
    public Usuario Creador { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string Nombre_Coleccion { get; set; } = string.Empty;

    public string Musica_Fondo_URL { get; set; } = string.Empty;
}
