using System.ComponentModel.DataAnnotations;

public class Usuario
{
    [Key]
    public int ID_Usuario { get; set; }

    [Required]
    public string Codigo_Usuario { get; set; } = string.Empty; // Único para búsquedas

    [Required]
    [EmailAddress]
    public string Correo { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    public DateTime Fecha_Nacimiento { get; set; }

    [Required]
    public string Contrasenia { get; set; } = string.Empty;

    public int Anios_Coleccionista { get; set; }

    [MaxLength(500)]
    public string Descripcion_Perfil { get; set; } = string.Empty;

    public string Foto_Perfil { get; set; } = string.Empty;
}
