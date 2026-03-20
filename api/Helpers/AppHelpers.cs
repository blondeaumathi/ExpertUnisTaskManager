using ExpertUnis.DTOs;
using FluentValidation.Results;

namespace ExpertUnis.Helpers;

/// <summary>
/// Classe helper pour les réponses d'API
/// </summary>
public class ApiResponseHelper
{
    /// <summary>
    /// Crée une réponse de succès
    /// </summary>
    public static ApiResponse<T> Success<T>(T? data, string message = "Opération réussie")
    {
        return new ApiResponse<T>
        {
            Success = true,
            Data = data,
            Message = message
        };
    }

    /// <summary>
    /// Crée une réponse d'erreur
    /// </summary>
    public static ApiResponse<T> Error<T>(string message, List<string>? errors = null)
    {
        return new ApiResponse<T>
        {
            Success = false,
            Message = message,
            Errors = errors ?? new List<string>()
        };
    }

    /// <summary>
    /// Crée une réponse à partir d'une validation FluentValidation
    /// </summary>
    public static ApiResponse<T> FromValidationResult<T>(ValidationResult result)
    {
        return new ApiResponse<T>
        {
            Success = false,
            Message = "Erreurs de validation",
            Errors = result.Errors.Select(e => e.ErrorMessage).ToList()
        };
    }
}

/// <summary>
/// Classe helper pour les opérations de date/heure
/// </summary>
public class DateHelper
{
    /// <summary>
    /// Vérifie si une tâche est en retard
    /// </summary>
    public static bool IsTaskOverdue(DateTime deadline, bool isCompleted)
    {
        return !isCompleted && DateTime.UtcNow > deadline;
    }

    /// <summary>
    /// Calcule le nombre de jours jusqu'à la deadline
    /// </summary>
    public static int GetDaysUntilDeadline(DateTime deadline)
    {
        return (int)(deadline - DateTime.UtcNow).TotalDays;
    }

    /// <summary>
    /// Vérifie si la deadline est dans les X prochains jours
    /// </summary>
    public static bool IsDeadlineWithinDays(DateTime deadline, int days)
    {
        var now = DateTime.UtcNow;
        return deadline >= now && deadline <= now.AddDays(days);
    }
}

/// <summary>
/// Classe helper pour les opérations de string
/// </summary>
public class StringHelper
{
    /// <summary>
    /// Parse une liste de services
    /// </summary>
    public static List<string> ParseServices(string? servicesString)
    {
        if (string.IsNullOrWhiteSpace(servicesString))
            return new List<string>();

        return servicesString
            .Split(',')
            .Select(s => s.Trim())
            .Where(s => !string.IsNullOrEmpty(s))
            .ToList();
    }

    /// <summary>
    /// Crée une string de services
    /// </summary>
    public static string JoinServices(List<string>? services)
    {
        if (services == null || services.Count == 0)
            return string.Empty;

        return string.Join(",", services);
    }

    /// <summary>
    /// Tronque une string
    /// </summary>
    public static string Truncate(string? value, int maxLength)
    {
        if (string.IsNullOrEmpty(value))
            return string.Empty;

        return value.Length <= maxLength ? value : value.Substring(0, maxLength) + "...";
    }
}

/// <summary>
/// Classe helper pour les enums
/// </summary>
public class EnumHelper
{
    /// <summary>
    /// Récupère le label français pour un enum
    /// </summary>
    public static string GetFrenchLabel(Enum value)
    {
        return value switch
        {
            // UserRole
            Models.UserRole.Admin => "Administrateur",
            Models.UserRole.Collaborateur => "Collaborateur",

            // TaskPriority
            Models.TaskPriority.Basse => "Basse",
            Models.TaskPriority.Normale => "Normale",
            Models.TaskPriority.Haute => "Haute",

            // TacheStatus
            Models.TacheStatus.AFaire => "À faire",
            Models.TacheStatus.EnCours => "En cours",
            Models.TacheStatus.AttenteClient => "En attente client",
            Models.TacheStatus.Termine => "Terminé",
            Models.TacheStatus.Archive => "Archivé",

            _ => value.ToString()
        };
    }

    /// <summary>
    /// Récupère une couleur pour un enum
    /// </summary>
    public static string GetColorCode(Enum value)
    {
        return value switch
        {
            // TaskPriority
            Models.TaskPriority.Basse => "#90EE90",
            Models.TaskPriority.Normale => "#FFD700",
            Models.TaskPriority.Haute => "#FF6B6B",

            // TacheStatus
            Models.TacheStatus.AFaire => "#87CEEB",
            Models.TacheStatus.EnCours => "#FFD700",
            Models.TacheStatus.AttenteClient => "#FFA500",
            Models.TacheStatus.Termine => "#90EE90",
            Models.TacheStatus.Archive => "#D3D3D3",

            _ => "#FFFFFF"
        };
    }
}
