using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExpertUnis.Models;

/// <summary>
/// Entité Client - stockée en PostgreSQL
/// </summary>
[Table("Clients")]
public class Client
{
    /// <summary>
    /// Identifiant unique
    /// </summary>
    [Key]
    [Column("Id")]
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Nom de la société
    /// </summary>
    [Required]
    [StringLength(255)]
    [Column("NomSociete")]
    public string NomSociete { get; set; } = string.Empty;

    /// <summary>
    /// Nom du contact
    /// </summary>
    [StringLength(100)]
    [Column("NomContact")]
    public string? NomContact { get; set; }

    /// <summary>
    /// Prénom du contact
    /// </summary>
    [StringLength(100)]
    [Column("PrenomContact")]
    public string? PrenomContact { get; set; }

    /// <summary>
    /// Notes internes concernant le client
    /// </summary>
    [Column("NotesInternes")]
    public string? NotesInternes { get; set; }

    /// <summary>
    /// Numéro de téléphone de contact
    /// </summary>
    [StringLength(20)]
    [Column("Number")]
    public string? Number { get; set; }

    /// <summary>
    /// Email de contact
    /// </summary>
    [StringLength(255)]
    [EmailAddress]
    [Column("Email")]
    public string? Email { get; set; }

    /// <summary>
    /// Date de création du client
    /// </summary>
    [Column("DateCreation")]
    public DateTime DateCreation { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Navigation vers les tâches liées au client
    /// </summary>
    public virtual ICollection<Tache> Taches { get; set; } = new List<Tache>();

    /// <summary>
    /// Services associés au client
    /// </summary>
    public virtual ICollection<ClientService> ClientServices { get; set; } = new List<ClientService>();

    /// <summary>
    /// Responsables associés au client
    /// </summary>
    public virtual ICollection<ClientResponsable> ClientResponsables { get; set; } = new List<ClientResponsable>();
}
