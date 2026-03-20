using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExpertUnis.Models;

/// <summary>
/// Table principale d'un utilisateur dans Postgres
/// </summary>
[Table("User")]
public class PostgresUser
{
    /// <summary>
    /// Identifiant unique (venant de la base SQL Server Auth)
    /// </summary>
    [Key]
    [Column("id")]
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Email de l'utilisateur
    /// </summary>
    [Required]
    [EmailAddress]
    [StringLength(256)]
    [Column("email")]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Nom complet de l'utilisateur
    /// </summary>
    [StringLength(100)]
    [Column("UserName")]
    public string UserName { get; set; } = string.Empty;

    /// <summary>
    /// Nom complet
    /// </summary>
    [Column("Name")]
    public string? Name { get; set; }

    /// <summary>
    /// Rôle de l'utilisateur (Admin, Collaborateur)
    /// </summary>
    [Required]
    [Column("role")]
    public UserRole Role { get; set; }

    /// <summary>
    /// Service ID principal
    /// </summary>
    [Column("service_id")]
    public int? ServiceId { get; set; }

    /// <summary>
    /// Date de création locale dans Postgres
    /// </summary>
    [Column("date_creation")]
    public DateTime DateCreation { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// Navigation vers le service
    /// </summary>
    [ForeignKey(nameof(ServiceId))]
    public virtual Service? Service { get; set; }

    public virtual ICollection<UserServiceUser> UserServices { get; set; } = new List<UserServiceUser>();
}
