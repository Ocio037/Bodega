using System.ComponentModel.DataAnnotations;

public class Tag
{
    [Key]
    public int ID_Tag { get; set; }

    [Required]
    [MaxLength(50)]
    public string Palabra_Clave { get; set; } = string.Empty;
}
