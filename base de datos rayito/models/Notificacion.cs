using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Notificacion
{
    [Key]
    public int ID_Notificacion { get; set; }

    public int ID_Usuario { get; set; }
    [ForeignKey("ID_Usuario")]
    public Usuario Usuario { get; set; } = null!;

    [Required]
    public string Tipo_Notificacion { get; set; } = string.Empty; // "Like", "Mensaje", "Invitación", etc.

    [Required]
    public string Mensaje { get; set; } = string.Empty;

    public bool Estado_Lectura { get; set; } // Booleano para saber si se leyó
}
