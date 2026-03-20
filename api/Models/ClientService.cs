using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExpertUnis.Models;

/// <summary>
/// Table de jonction entre Client et Service
/// </summary>
[Table("ClientServices")]
public class ClientService
{
    [Required]
    public Guid ClientId { get; set; }
    public virtual Client Client { get; set; } = null!;

    [Required]
    public int ServiceId { get; set; }
    public virtual Service Service { get; set; } = null!;
}
