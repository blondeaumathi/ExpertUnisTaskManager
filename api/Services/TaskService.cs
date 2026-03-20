using ExpertUnis.Data;
using ExpertUnis.DTOs;
using ExpertUnis.Models;
using Microsoft.EntityFrameworkCore;

namespace ExpertUnis.Services;

/// <summary>
/// Implémentation du service métier pour les tâches
/// </summary>
public class TaskService : ITaskService
{
    private readonly BusinessDbContext _businessDbContext;
    private readonly ILogger<TaskService> _logger;
    private readonly IUserService _userService;

    public TaskService(BusinessDbContext businessDbContext, ILogger<TaskService> logger, IUserService userService)
    {
        _businessDbContext = businessDbContext;
        _logger = logger;
        _userService = userService;
    }

    /// <summary>
    /// Récupère une tâche par son ID
    /// </summary>
    public async Task<TacheDto?> GetTaskByIdAsync(Guid taskId)
    {
        try
        {
            var task = await _businessDbContext.Taches
                .AsNoTracking()
                .Include(t => t.Client)
                .Include(t => t.TacheServices).ThenInclude(ts => ts.Service)
                .Include(t => t.TacheResponsables).ThenInclude(tr => tr.Responsable)
                .FirstOrDefaultAsync(t => t.Id == taskId);

            if (task == null) return null;
            
            var dtos = await MapTasksToDtoAsync(new List<Tache> { task });
            return dtos.FirstOrDefault();
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la récupération de la tâche {taskId}: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Récupère toutes les tâches avec pagination
    /// </summary>
    public async Task<PaginatedResultDto<TacheDto>> GetAllTasksAsync(int pageNumber = 1, int pageSize = 20, string? currentUserId = null, string[]? allowedServices = null)
    {
        try
        {
            var query = _businessDbContext.Taches.AsNoTracking()
                .Include(t => t.Client)
                .Include(t => t.TacheServices).ThenInclude(ts => ts.Service)
                .Include(t => t.TacheResponsables).ThenInclude(tr => tr.Responsable);

            var totalCount = await query.CountAsync();

            var tasks = await query
                .OrderByDescending(t => t.Priorite)
                .ThenBy(t => t.Deadline)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var dtos = await MapTasksToDtoAsync(tasks);

            return new PaginatedResultDto<TacheDto>
            {
                Items = dtos,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la récupération des tâches: {ex.Message}");
            return new PaginatedResultDto<TacheDto>();
        }
    }

    /// <summary>
    /// Filtre les tâches selon les critères
    /// </summary>
    public async Task<PaginatedResultDto<TacheDto>> FilterTasksAsync(TaskFilterDto filter, string? currentUserId = null, string[]? allowedServices = null)
    {
        try
        {
            IQueryable<Tache> query = _businessDbContext.Taches.AsNoTracking()
                .Include(t => t.Client)
                .Include(t => t.TacheServices).ThenInclude(ts => ts.Service)
                .Include(t => t.TacheResponsables).ThenInclude(tr => tr.Responsable);

            // Authorization: if user is not admin, apply context restrictions
            if (!string.IsNullOrEmpty(currentUserId))
            {
                // visible si responsable ou si service autorisé
                query = query.Where(t => t.TacheResponsables.Any(tr => tr.ResponsableId == currentUserId) ||
                                         (allowedServices != null && t.TacheServices.Any(ts => allowedServices.Contains(ts.ServiceId.ToString()))));
            }

            // Filters
            if (!string.IsNullOrEmpty(filter.Service) && int.TryParse(filter.Service, out var serviceId))
            {
                query = query.Where(t => t.TacheServices.Any(ts => ts.ServiceId == serviceId));
            }

            if (!string.IsNullOrEmpty(filter.Status) && Enum.TryParse<TacheStatus>(filter.Status, out var status))
            {
                query = query.Where(t => t.Statut == status);
            }

            if (!string.IsNullOrEmpty(filter.ResponsibleUserId))
            {
                query = query.Where(t => t.TacheResponsables.Any(tr => tr.ResponsableId == filter.ResponsibleUserId));
            }

            if (filter.ClientId.HasValue)
            {
                query = query.Where(t => t.ClientId == filter.ClientId.Value);
            }

            if (filter.DeadlineFrom.HasValue)
            {
                query = query.Where(t => t.Deadline >= filter.DeadlineFrom.Value);
            }

            if (filter.DeadlineTo.HasValue)
            {
                query = query.Where(t => t.Deadline <= filter.DeadlineTo.Value);
            }

            if (!string.IsNullOrEmpty(filter.SearchText))
            {
                query = query.Where(t => t.Titre.Contains(filter.SearchText) ||
                                        (t.CommentaireInterne != null && t.CommentaireInterne.Contains(filter.SearchText)));
            }

            var totalCount = await query.CountAsync();

            var tasks = await query
                .OrderByDescending(t => t.Priorite)
                .ThenBy(t => t.Deadline)
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            var dtos = await MapTasksToDtoAsync(tasks);

            return new PaginatedResultDto<TacheDto>
            {
                Items = dtos,
                TotalCount = totalCount,
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize
            };
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors du filtrage des tâches: {ex.Message}");
            return new PaginatedResultDto<TacheDto>();
        }
    }

    /// <summary>
    /// Crée une nouvelle tâche
    /// </summary>
    public async Task<TacheDto?> CreateTaskAsync(CreateTacheRequest request)
    {
        try
        {
            if (!Enum.TryParse<TaskPriority>(request.Priority, out var priority))
                priority = TaskPriority.Normale;

            var task = new Tache
            {
                Id = Guid.NewGuid(),
                Titre = request.Title,
                CommentaireInterne = request.Description,
                ClientId = request.ClientId,
                DateCreation = DateTime.UtcNow,
                Deadline = request.Deadline.Kind == DateTimeKind.Unspecified 
                    ? DateTime.SpecifyKind(request.Deadline, DateTimeKind.Utc)
                    : request.Deadline.ToUniversalTime(),
                Priorite = priority,
                Statut = TacheStatus.AFaire
            };

            // Ajouter les services
            foreach (var serviceId in request.ServiceIds)
            {
                task.TacheServices.Add(new TacheService { ServiceId = serviceId });
            }

            // Ajouter les responsables
            foreach (var respId in request.ResponsibleUserIds)
            {
                task.TacheResponsables.Add(new TacheResponsable { ResponsableId = respId });
            }

            _businessDbContext.Taches.Add(task);
            await _businessDbContext.SaveChangesAsync();

            return await GetTaskByIdAsync(task.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la création de la tâche: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Met à jour une tâche
    /// </summary>
    public async Task<TacheDto?> UpdateTaskAsync(Guid taskId, UpdateTacheRequest request)
    {
        try
        {
            var task = await _businessDbContext.Taches
                .Include(t => t.TacheServices)
                .Include(t => t.TacheResponsables)
                .FirstOrDefaultAsync(t => t.Id == taskId);
            
            if (task == null) return null;

            if (Enum.TryParse<TaskPriority>(request.Priority, out var priority))
                task.Priorite = priority;

            if (Enum.TryParse<TacheStatus>(request.Status, out var status))
            {
                task.Statut = status;
            }

            task.Titre = request.Title;
            task.CommentaireInterne = request.Description;
            task.ClientId = request.ClientId;
            task.Deadline = request.Deadline;

            // Sync Services
            task.TacheServices.Clear();
            foreach (var sid in request.ServiceIds)
            {
                task.TacheServices.Add(new TacheService { ServiceId = sid });
            }

            // Sync Responsables
            task.TacheResponsables.Clear();
            foreach (var rid in request.ResponsibleUserIds)
            {
                task.TacheResponsables.Add(new TacheResponsable { ResponsableId = rid });
            }

            _businessDbContext.Taches.Update(task);
            await _businessDbContext.SaveChangesAsync();

            return await GetTaskByIdAsync(taskId);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la récupération de la tâche {taskId}: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Met à jour rapidement le statut d'une tâche
    /// </summary>
    public async Task<TacheDto?> UpdateTaskStatusAsync(Guid taskId, UpdateTaskStatusRequest request)
    {
        try
        {
            var task = await _businessDbContext.Taches
                .Include(t => t.Client)
                .Include(t => t.TacheServices).ThenInclude(ts => ts.Service)
                .Include(t => t.TacheResponsables).ThenInclude(tr => tr.Responsable)
                .FirstOrDefaultAsync(t => t.Id == taskId);

            if (task == null) return null;

            if (Enum.TryParse<TacheStatus>(request.Status, out var status))
            {
                task.Statut = status;
                
                // If status is completed, set completed date if we had one (but we don't in model yet)
                // if (status == TacheStatus.Termine) task.CompletedAt = DateTime.UtcNow;
            }

            if (!string.IsNullOrEmpty(request.InternalComment))
                task.CommentaireInterne = request.InternalComment;

            _businessDbContext.Taches.Update(task);
            await _businessDbContext.SaveChangesAsync();

            return MapToDto(task);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la mise à jour du statut de la tâche {taskId}: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Supprime une tâche
    /// </summary>
    public async Task<bool> DeleteTaskAsync(Guid taskId)
    {
        try
        {
            var task = await _businessDbContext.Taches.FirstOrDefaultAsync(t => t.Id == taskId);
            if (task == null) return false;

            _businessDbContext.Taches.Remove(task);
            await _businessDbContext.SaveChangesAsync();

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la suppression de la tâche {taskId}: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Récupère les tâches en retard
    /// </summary>
    public async Task<List<TacheDto>> GetOverdueTasksAsync()
    {
        try
        {
            var now = DateTime.UtcNow;
            var tasks = await _businessDbContext.Taches
                .AsNoTracking()
                .Include(t => t.Client)
                .Include(t => t.TacheServices).ThenInclude(ts => ts.Service)
                .Include(t => t.TacheResponsables).ThenInclude(tr => tr.Responsable)
                .Where(t => t.Deadline < now && 
                           t.Statut != TacheStatus.Termine && 
                           t.Statut != TacheStatus.Archive)
                .OrderBy(t => t.Deadline)
                .ToListAsync();

            return await MapTasksToDtoAsync(tasks);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la récupération des tâches en retard: {ex.Message}");
            return new List<TacheDto>();
        }
    }

    /// <summary>
    /// Récupère les tâches avec échéance dans les 7 prochains jours
    /// </summary>
    public async Task<List<TacheDto>> GetTasksDueWithin7DaysAsync()
    {
        try
        {
            var now = DateTime.UtcNow;
            var sevenDaysFromNow = now.AddDays(7);

            var tasks = await _businessDbContext.Taches
                .AsNoTracking()
                .Include(t => t.Client)
                .Include(t => t.TacheServices).ThenInclude(ts => ts.Service)
                .Include(t => t.TacheResponsables).ThenInclude(tr => tr.Responsable)
                .Where(t => t.Deadline >= now && 
                           t.Deadline <= sevenDaysFromNow &&
                           t.Statut != TacheStatus.Termine && 
                           t.Statut != TacheStatus.Archive)
                .OrderBy(t => t.Deadline)
                .ToListAsync();

            return await MapTasksToDtoAsync(tasks);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la récupération des tâches dues dans 7 jours: {ex.Message}");
            return new List<TacheDto>();
        }
    }

    /// <summary>
    /// Récupère les tâches d'un utilisateur
    /// </summary>
    public async Task<List<TacheDto>> GetUserTasksAsync(string userId)
    {
        try
        {
            var tasks = await _businessDbContext.Taches
                .AsNoTracking()
                .Include(t => t.Client)
                .Include(t => t.TacheServices).ThenInclude(ts => ts.Service)
                .Include(t => t.TacheResponsables).ThenInclude(tr => tr.Responsable)
                .Where(t => t.TacheResponsables.Any(tr => tr.ResponsableId == userId))
                .OrderByDescending(t => t.Priorite)
                .ThenBy(t => t.Deadline)
                .ToListAsync();

            return await MapTasksToDtoAsync(tasks);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la récupération des tâches de l'utilisateur {userId}: {ex.Message}");
            return new List<TacheDto>();
        }
    }

    /// <summary>
    /// Récupère les tâches d'un service
    /// </summary>
    public async Task<List<TacheDto>> GetServiceTasksAsync(string service)
    {
        try
        {
            if (!int.TryParse(service, out var serviceId))
                return new List<TacheDto>();

            var tasks = await _businessDbContext.Taches
                .AsNoTracking()
                .Include(t => t.Client)
                .Include(t => t.TacheServices).ThenInclude(ts => ts.Service)
                .Include(t => t.TacheResponsables).ThenInclude(tr => tr.Responsable)
                .Where(t => t.TacheServices.Any(ts => ts.ServiceId == serviceId))
                .OrderByDescending(t => t.Priorite)
                .ThenBy(t => t.Deadline)
                .ToListAsync();

            return await MapTasksToDtoAsync(tasks);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la récupération des tâches du service {service}: {ex.Message}");
            return new List<TacheDto>();
        }
    }

    /// <summary>
    /// Mappe une Task vers un TacheDto
    /// </summary>
    private TacheDto MapToDto(Tache task, Dictionary<string, UserDto>? userCache = null)
    {
        var now = DateTime.UtcNow;
        var isOverdue = task.Statut != TacheStatus.Termine && task.Statut != TacheStatus.Archive && now > task.Deadline;
        var daysUntilDeadline = (int)(task.Deadline - now).TotalDays;

        var services = task.TacheServices
            .Select(ts => ts.Service?.Nom ?? ts.ServiceId.ToString())
            .ToList();

        var serviceIds = task.TacheServices
            .Select(ts => ts.ServiceId)
            .ToList();

        var responsibleIds = task.TacheResponsables
            .Select(tr => tr.ResponsableId)
            .ToList();

        var responsibleNames = task.TacheResponsables
            .Select(tr => 
            {
                if (tr.Responsable != null)
                {
                    return !string.IsNullOrEmpty(tr.Responsable.Name) ? tr.Responsable.Name : tr.Responsable.UserName;
                }
                
                if (userCache != null && userCache.TryGetValue(tr.ResponsableId, out var user))
                {
                    return user.Name ?? user.UserName;
                }

                return tr.ResponsableId;
            })
            .ToList();

        return new TacheDto
        {
            Id = task.Id,
            Title = task.Titre,
            Description = task.CommentaireInterne,
            ClientId = task.ClientId,
            ClientName = task.Client?.NomSociete,
            Services = services,
            ServiceIds = serviceIds,
            ResponsibleUserIds = responsibleIds,
            ResponsibleUserNames = responsibleNames,
            CreatedAt = task.DateCreation,
            Deadline = task.Deadline,
            Priority = task.Priorite.ToString(),
            Status = task.Statut.ToString(),
            InternalComment = task.CommentaireInterne,
            UpdatedAt = null,
            CompletedAt = null,
            IsOverdue = isOverdue,
            DaysUntilDeadline = daysUntilDeadline
        };
    }

    /// <summary>
    /// Helper : mapper les tâches en batch
    /// </summary>
    public async Task<List<TacheDto>> MapTasksToDtoAsync(List<Tache> tasks)
    {
        // Collecter les IDs de responsables uniques qui n'ont pas déjà été chargés
        var userIds = tasks
            .SelectMany(t => t.TacheResponsables)
            .Where(tr => tr.Responsable == null)
            .Select(tr => tr.ResponsableId)
            .Distinct()
            .ToList();

        // Fetcher les users manquants si besoin
        var userCache = new Dictionary<string, UserDto>();
        if (userIds.Count > 0)
        {
            userCache = await _userService.GetUsersByIdsAsync(userIds);
        }

        // Mapper avec le cache
        return tasks.Select(t => MapToDto(t, userCache)).ToList();
    }
}
