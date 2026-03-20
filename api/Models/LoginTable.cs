using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExpertUnis.Models;

/// <summary>
/// Table Login simple - 4 colonnes (Id, Name, FirstName, Password)
/// </summary>
[Table("Login")]
public class LoginTable
{
    /// <summary>
    /// Id auto-increment
    /// </summary>
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    /// <summary>
    /// Nom (LastName)
    /// </summary>
    [Required]
    [StringLength(64)]
    [Column("Name")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Prénom (FirstName)
    /// </summary>
    [Required]
    [StringLength(64)]
    [Column("FirstName")]
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// Email (Identifiant de connexion)
    /// </summary>
    [Required]
    [StringLength(256)]
    [Column("Email")]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Mot de passe (haché)
    /// </summary>
    [Required]
    [Column("Password")]
    public string Password { get; set; } = string.Empty;
}
