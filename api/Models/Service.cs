using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExpertUnis.Models;

/// <summary>
/// Table des services (ex: Compta, Juridique)
/// </summary>
[Table("Service")]
public class Service
{
    /// <summary>
    /// Identifiant unique
    /// </summary>
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; set; }

    /// <summary>
    /// Nom du service
    /// </summary>
    [Required]
    [StringLength(100)]
    [Column("name")]
    public string Nom { get; set; } = string.Empty;
}
