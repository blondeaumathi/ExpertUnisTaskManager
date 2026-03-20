using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExpertUnis.Models;

/// <summary>
/// Entité Tâche - stockée en PostgreSQL
/// </summary>
[Table("Taches")]
public class Tache
{
    /// <summary>
    /// Identifiant unique
    /// </summary>
    [Key]
    [Column("Id")]
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Titre/objet de la tâche
    /// </summary>
    [Required]
    [StringLength(500)]
    [Column("Titre")]
    public string Titre { get; set; } = string.Empty;

    /// <summary>
    /// Commentaires internes (visibles uniquement par le cabinet)
    /// </summary>
    [Column("CommentaireInterne")]
    public string? CommentaireInterne { get; set; }

    /// <summary>
    /// FK vers le client
    /// </summary>
    [Required]
    [Column("ClientId")]
    public Guid ClientId { get; set; }

    /// <summary>
    /// Liste des services rattachés à cette tâche
    /// </summary>
    public virtual ICollection<TacheService> TacheServices { get; set; } = new List<TacheService>();

    /// <summary>
    /// Liste des responsables rattachés à cette tâche
    /// </summary>
    public virtual ICollection<TacheResponsable> TacheResponsables { get; set; } = new List<TacheResponsable>();

    /// <summary>
    /// Date de création de la tâche
    /// </summary>
    [Column("DateCreation")]
    public DateTime DateCreation { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Date limite de la tâche
    /// </summary>
    [Required]
    [Column("Deadline")]
    public DateTime Deadline { get; set; }

    /// <summary>
    /// Priorité de la tâche
    /// </summary>
    [Column("Priorite")]
    public TaskPriority Priorite { get; set; } = TaskPriority.Normale;

    /// <summary>
    /// Statut actuel de la tâche
    /// </summary>
    [Required]
    [Column("Statut")]
    public TacheStatus Statut { get; set; } = TacheStatus.AFaire;

    /// <summary>
    /// Navigation vers le client
    /// </summary>
    [ForeignKey(nameof(ClientId))]
    public virtual Client? Client { get; set; }
}
