using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace apiConciertos.Models;

[Table("eventos_examen")]
public class Evento
{
    [Key]
    [Column("idevento")]
    public int IdEvento { get; set; }
    
    [Column("nombre")]
    [Required]
    [MaxLength(50)]
    public string Nombre { get; set; } = string.Empty;
    
    [Column("artista")]
    [Required]
    [MaxLength(50)]
    public string Artista { get; set; } = string.Empty;
    
    [Column("idcategoria")]
    public int IdCategoria { get; set; }
    
    [Column("imagen")]
    [Required]
    [MaxLength(1000)]
    public string Imagen { get; set; } = string.Empty;

    [ForeignKey("IdCategoria")]
    public virtual Categoria? Categoria { get; set; }
}
