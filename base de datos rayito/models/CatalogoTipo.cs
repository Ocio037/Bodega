using System.ComponentModel.DataAnnotations;

public class CatalogoTipo

{
    [Key] // Indica que esta es la Llave Primaria (PK)
    public int ID_Tipo { get; set; }

    [Required] // Hace que el campo sea obligatorio
    [MaxLength(100)] // Límite de caracteres
    public string Nombre { get; set; } = string.Empty;
}
