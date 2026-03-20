using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace ExpertUnis.Models;

/// <summary>
/// Entité utilisateur pour Identity + métier personnalisé
/// </summary>
public class User : IdentityUser
{
    /// <summary>
    /// Rôle utilisateur (Admin/Collaborateur)
    /// </summary>
    [Required]
    public UserRole Role { get; set; } = UserRole.Collaborateur;

    /// <summary>
    /// Nom complet de l'utilisateur
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Services assignés au collaborateur (séparés par virgule)
    /// Format: "Compta,Juridique,Social"
    /// </summary>
    public string? AssignedServices { get; set; }

    /// <summary>
    /// Date de création du compte
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Boolean pour activer/désactiver l'utilisateur
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Dernière connexion
    /// </summary>
    public DateTime? LastLoginAt { get; set; }

    // Navigation properties removed to avoid EF Core cross-database schema contamination

    /// <summary>
    /// Token de rafraîchissement (persisté en base)
    /// </summary>
    public string? RefreshToken { get; set; }

    /// <summary>
    /// Date d'expiration du refresh token
    /// </summary>
    public DateTime? RefreshTokenExpiryTime { get; set; }
}
