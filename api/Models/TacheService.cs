using System.ComponentModel.DataAnnotations.Schema;

namespace ExpertUnis.Models;

/// <summary>
/// Table de liaison entre Tache et Service
/// </summary>
[Table("TacheServices")]
public class TacheService
{
    public Guid TacheId { get; set; }
    public int ServiceId { get; set; }

    [ForeignKey(nameof(TacheId))]
    public virtual Tache Tache { get; set; } = null!;

    [ForeignKey(nameof(ServiceId))]
    public virtual Service Service { get; set; } = null!;
}
