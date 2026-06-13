using System.ComponentModel.DataAnnotations;

public class CatalogoEdicion
{
    [Key] // Indica que esta es la Llave Primaria (PK)
    public int ID_Edicion { get; set; }

    [Required] // Hace que el campo sea obligatorio
    [MaxLength(100)] // Límite de caracteres
    public string Nombre { get; set; } = string.Empty;
}
