using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExpertUnis.Models;

/// <summary>
/// Table de jonction entre Client et Responsable (PostgresUser)
/// </summary>
[Table("ClientResponsables")]
public class ClientResponsable
{
    [Required]
    public Guid ClientId { get; set; }
    public virtual Client Client { get; set; } = null!;

    [Required]
    public string ResponsableId { get; set; } = string.Empty;
    public virtual PostgresUser Responsable { get; set; } = null!;
}
