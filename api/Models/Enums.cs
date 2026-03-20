namespace ExpertUnis.Models;

/// <summary>
/// Énumération des rôles utilisateur
/// </summary>
public enum UserRole
{
    Admin = 0,
    Collaborateur = 1
}

/// <summary>
/// Énumération des priorités de tâche
/// </summary>
public enum TaskPriority
{
    Basse = 0,
    Normale = 1,
    Haute = 2
}

/// <summary>
/// Énumération des statuts de tâche
/// </summary>
public enum TacheStatus
{
    AFaire = 0,
    EnCours = 1,
    AttenteClient = 2,
    Termine = 3,
    Archive = 4
}
