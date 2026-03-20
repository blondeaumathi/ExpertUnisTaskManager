using System.ComponentModel.DataAnnotations.Schema;

namespace ExpertUnis.Models;

/// <summary>
/// Table de liaison entre Tache et Responsable (PostgresUser)
/// </summary>
[Table("TacheResponsables")]
public class TacheResponsable
{
    public Guid TacheId { get; set; }
    public string ResponsableId { get; set; } = string.Empty;

    [ForeignKey(nameof(TacheId))]
    public virtual Tache Tache { get; set; } = null!;

    [ForeignKey(nameof(ResponsableId))]
    public virtual PostgresUser Responsable { get; set; } = null!;
}
