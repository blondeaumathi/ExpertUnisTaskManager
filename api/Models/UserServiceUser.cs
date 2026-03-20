using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExpertUnis.Models;

/// <summary>
/// Table de liaison métier - stockée en PostgreSQL pour gérer le rôle interne aux services
/// </summary>
[Table("UserService")]
public class UserServiceUser
{
    /// <summary>
    /// FK vers le nom du User ID Principal
    /// </summary>
    public string UserId { get; set; } = string.Empty;

    [Column("ServiceId")]
    public int ServiceId { get; set; }

    /// <summary>
    /// Rôle de l'utilisateur dans ce service (simplifié via enum)
    /// </summary>
    [Required]
    [Column("RoleId")]
    public UserRole RoleId { get; set; }

    /// <summary>
    /// L'utilisateur PostgreSQL rattaché
    /// </summary>
    [ForeignKey(nameof(UserId))]
    public virtual PostgresUser? User { get; set; }

    [ForeignKey(nameof(ServiceId))]
    public virtual Service? Service { get; set; }
}
