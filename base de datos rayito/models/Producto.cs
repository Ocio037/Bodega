using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Producto
{
    [Key]
    public int ID_Producto { get; set; } // [cite: 88]

    [Required]
    [MaxLength(150)]
    public string Nombre_Producto { get; set; } = string.Empty; // [cite: 89]

    public int Anio { get; set; } // [cite: 90] (Usamos 'Anio' para evitar problemas con la 'ñ')

    public decimal? Costo { get; set; } // [cite: 104] (El '?' lo hace opcional/nullable)

    [MaxLength(500)]
    public string Descripcion { get; set; } = string.Empty; // [cite: 104]

    public string Imagen_Producto { get; set; } = string.Empty; // [cite: 105]

    // ==========================================================
    // LLAVES FORÁNEAS (RELACIONES)
    // ==========================================================

    // Relación con la Colección a la que pertenece
    public int ID_Coleccion { get; set; } // [cite: 88]
    [ForeignKey("ID_Coleccion")]
    public Coleccion Coleccion { get; set; } = null!;

    // Catálogo: Marca
    public int ID_Marca { get; set; } // [cite: 91]
    [ForeignKey("ID_Marca")]
    public CatalogoMarca Marca { get; set; } = null!;

    // Catálogo: Origen
    public int ID_Origen { get; set; } // [cite: 94]
    [ForeignKey("ID_Origen")]
    public CatalogoOrigen Origen { get; set; } = null!;

    // Catálogo: Tipo
    public int ID_Tipo { get; set; } // [cite: 95]
    [ForeignKey("ID_Tipo")]
    public CatalogoTipo Tipo { get; set; } = null!;

    // Catálogo: Edición
    public int ID_Edicion { get; set; } // [cite: 100]
    [ForeignKey("ID_Edicion")]
    public CatalogoEdicion Edicion { get; set; } = null!;

    // Catálogo: Estado
    public int ID_Estado { get; set; } // [cite: 101]
    [ForeignKey("ID_Estado")]
    public CatalogoEstado Estado { get; set; } = null!;

    // Catálogo: Número de Piezas
    public int ID_Num_Piezas { get; set; } // [cite: 102]
    [ForeignKey("ID_Num_Piezas")]
    public CatalogoNumPiezas NumPiezas { get; set; } = null!;

    // Catálogo: Dificultad
    public int ID_Dificultad { get; set; } // [cite: 103]
    [ForeignKey("ID_Dificultad")]
    public CatalogoDificultad Dificultad { get; set; } = null!;
}
