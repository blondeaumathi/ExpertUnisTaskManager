using ExpertUnis.Data;
using ExpertUnis.DTOs;
using ExpertUnis.Models;
using Microsoft.EntityFrameworkCore;


namespace ExpertUnis.Services;

/// <summary>
/// Implémentation du service métier pour le dashboard
/// </summary>
public class DashboardService : IDashboardService
{
    private readonly BusinessDbContext _businessDbContext;
    private readonly ITaskService _taskService;
    private readonly ILogger<DashboardService> _logger;

    public DashboardService(BusinessDbContext businessDbContext, ITaskService taskService, ILogger<DashboardService> logger)
    {
        _businessDbContext = businessDbContext;
        _taskService = taskService;
        _logger = logger;
    }

    /// <summary>
    /// Récupère les statistiques globales du dashboard
    /// </summary>
    public async Task<DashboardStatsDto> GetDashboardStatsAsync()
    {
        try
        {
            var now = DateTime.UtcNow;
            var thisMonthStart = new DateTime(now.Year, now.Month, 1);

            // counts done directly in SQL for performance
            var inProgressCount = await _businessDbContext.Taches.AsNoTracking()
                .CountAsync(t => t.Statut == TacheStatus.EnCours);

            var overdueCount = await _businessDbContext.Taches.AsNoTracking()
                .CountAsync(t => t.Statut != TacheStatus.Termine &&
                                 t.Statut != TacheStatus.Archive &&
                                 t.Deadline < now);

            var dueWithin7Days = await _businessDbContext.Taches.AsNoTracking()
                .CountAsync(t => t.Statut != TacheStatus.Termine &&
                                 t.Statut != TacheStatus.Archive &&
                                 t.Deadline >= now &&
                                 t.Deadline <= now.AddDays(7));

            var completedThisMonth = await _businessDbContext.Taches.AsNoTracking()
                .CountAsync(t => t.Statut == TacheStatus.Termine &&
                                 t.DateCreation >= thisMonthStart && 
                                 t.DateCreation <= now);

            // Stats by Service (multi-select)
            var tasksByServiceEntities = await _businessDbContext.TacheServices.AsNoTracking()
                .Include(ts => ts.Service)
                .ToListAsync();

            var tasksByService = tasksByServiceEntities
                .GroupBy(ts => ts.Service?.Nom ?? "Sans service")
                .ToDictionary(g => g.Key, g => g.Count());

            var allTasks = await _businessDbContext.Taches.AsNoTracking()
                .Include(t => t.Client)
                .Include(t => t.TacheServices).ThenInclude(ts => ts.Service)
                .Include(t => t.TacheResponsables).ThenInclude(tr => tr.Responsable)
                .ToListAsync();

            // Stats by Responsible (multi-select)
            var tasksByResponsibleEntities = await _businessDbContext.TacheResponsables.AsNoTracking()
                .Include(tr => tr.Responsable)
                .ToListAsync();

            var tasksByResponsible = tasksByResponsibleEntities
                .GroupBy(tr => tr.Responsable?.Name ?? tr.Responsable?.UserName ?? tr.Responsable?.Email ?? "Non assigné")
                .ToDictionary(g => g.Key, g => g.Count());

            var tasksByStatus = await _businessDbContext.Taches.AsNoTracking()
                .GroupBy(t => t.Statut)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToDictionaryAsync(k => k.Status.ToString(), v => v.Count);

            var urgentTasks = await _taskService.MapTasksToDtoAsync(allTasks
                .Where(t => (t.Priorite == TaskPriority.Haute || 
                            (t.Statut != TacheStatus.Termine && t.Statut != TacheStatus.Archive && t.Deadline < now.AddDays(3))) &&
                           t.Statut != TacheStatus.Termine &&
                           t.Statut != TacheStatus.Archive)
                .OrderBy(t => t.Deadline)
                .Take(10)
                .ToList());

            return new DashboardStatsDto
            {
                TotalTasksInProgress = inProgressCount,
                OverdueTasks = overdueCount,
                TasksDueWithin7Days = dueWithin7Days,
                CompletedTasksThisMonth = completedThisMonth,
                TasksByService = tasksByService,
                TasksByResponsible = tasksByResponsible,
                TasksByStatus = tasksByStatus,
                UrgentTasks = urgentTasks
            };
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la récupération des statistiques du dashboard: {ex.Message}");
            return new DashboardStatsDto();
        }
    }

    /// <summary>
    /// Récupère les statistiques du dashboard pour un utilisateur spécifique
    /// </summary>
    public async Task<DashboardStatsDto> GetDashboardStatsByUserAsync(string userId)
    {
        try
        {
            var now = DateTime.UtcNow;
            var thisMonthStart = new DateTime(now.Year, now.Month, 1);

            var baseQuery = _businessDbContext.Taches.AsNoTracking()
                .Where(t => t.TacheResponsables.Any(tr => tr.ResponsableId == userId));

            var inProgressCount = await baseQuery.CountAsync(t => t.Statut == TacheStatus.EnCours);
            var overdueCount = await baseQuery.CountAsync(t => t.Statut != TacheStatus.Termine &&
                                                              t.Statut != TacheStatus.Archive &&
                                                              t.Deadline < now);
            var dueWithin7Days = await baseQuery.CountAsync(t => t.Statut != TacheStatus.Termine &&
                                                                 t.Statut != TacheStatus.Archive &&
                                                                 t.Deadline >= now &&
                                                                 t.Deadline <= now.AddDays(7));
            var completedThisMonth = await baseQuery.CountAsync(t => t.Statut == TacheStatus.Termine &&
                                                                      t.DateCreation >= thisMonthStart &&
                                                                      t.DateCreation <= now);

            var tasksByServiceEntities = await baseQuery
                .Include(t => t.TacheServices)
                    .ThenInclude(ts => ts.Service)
                .ToListAsync();

            var tasksByService = tasksByServiceEntities
                .SelectMany(t => t.TacheServices)
                .GroupBy(ts => ts.Service?.Nom ?? "Sans service")
                .ToDictionary(g => g.Key, g => g.Count());

            var tasksByStatus = await baseQuery
                .GroupBy(t => t.Statut)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToDictionaryAsync(k => k.Status.ToString(), v => v.Count);

            // urgent tasks pour l'utilisateur
            var urgentTasksEntities = await baseQuery.Include(t=>t.Client)
                .Include(t => t.TacheServices).ThenInclude(ts => ts.Service)
                .Include(t => t.TacheResponsables).ThenInclude(tr => tr.Responsable)
                .Where(t => (t.Priorite == TaskPriority.Haute ||
                            (t.Statut != TacheStatus.Termine && t.Statut != TacheStatus.Archive && t.Deadline < now.AddDays(3))) &&
                           t.Statut != TacheStatus.Termine &&
                           t.Statut != TacheStatus.Archive)
                .OrderBy(t => t.Deadline)
                .Take(10)
                .ToListAsync();

            var urgentTasks = await _taskService.MapTasksToDtoAsync(urgentTasksEntities);

            return new DashboardStatsDto
            {
                TotalTasksInProgress = inProgressCount,
                OverdueTasks = overdueCount,
                TasksDueWithin7Days = dueWithin7Days,
                CompletedTasksThisMonth = completedThisMonth,
                TasksByService = tasksByService,
                TasksByStatus = tasksByStatus,
                UrgentTasks = urgentTasks
            };
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la récupération des statistiques du dashboard pour l'utilisateur {userId}: {ex.Message}");
            return new DashboardStatsDto();
        }
    }

    /// <summary>
    /// Récupère les tâches urgentes
    /// </summary>
    public async Task<List<TacheDto>> GetUrgentTasksAsync()
    {
        try
        {
            var now = DateTime.UtcNow;
            var urgentTasks = await _businessDbContext.Taches
                .AsNoTracking()
                .Include(t => t.Client)
                .Include(t => t.TacheServices).ThenInclude(ts => ts.Service)
                .Include(t => t.TacheResponsables).ThenInclude(tr => tr.Responsable)
                .Where(t => (t.Priorite == TaskPriority.Haute || t.Deadline < now.AddDays(3)) &&
                           t.Statut != TacheStatus.Termine &&
                           t.Statut != TacheStatus.Archive)
                .OrderBy(t => t.Deadline)
                .Take(20)
                .ToListAsync();

            return await _taskService.MapTasksToDtoAsync(urgentTasks);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la récupération des tâches urgentes: {ex.Message}");
            return new List<TacheDto>();
        }
    }

    /// <summary>
    /// Récupère les tâches groupées par service
    /// </summary>
    public async Task<Dictionary<string, int>> GetTasksGroupedByServiceAsync()
    {
        try
        {
            var relations = await _businessDbContext.TacheServices.AsNoTracking()
                .Include(ts => ts.Service)
                .ToListAsync();
            return relations
                .GroupBy(ts => ts.Service?.Nom ?? "Sans service")
                .ToDictionary(g => g.Key, g => g.Count());
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors du regroupement des tâches par service: {ex.Message}");
            return new Dictionary<string, int>();
        }
    }

    /// <summary>
    /// Récupère les tâches groupées par responsable
    /// </summary>
    public async Task<Dictionary<string, int>> GetTasksGroupedByResponsibleAsync()
    {
        try
        {
            var relations = await _businessDbContext.TacheResponsables.AsNoTracking()
                .Include(tr => tr.Responsable)
                .ToListAsync();
            return relations
                .GroupBy(tr => tr.Responsable?.Name ?? tr.Responsable?.UserName ?? tr.Responsable?.Email ?? "Non assigné")
                .ToDictionary(g => g.Key, g => g.Count());
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors du regroupement des tâches par responsable: {ex.Message}");
            return new Dictionary<string, int>();
        }
    }

    /// <summary>
    /// Récupère les tâches groupées par statut
    /// </summary>
    public async Task<Dictionary<string, int>> GetTasksGroupedByStatusAsync()
    {
        try
        {
            var tasks = await _businessDbContext.Taches.AsNoTracking().ToListAsync();
            return tasks
                .GroupBy(t => t.Statut)
                .ToDictionary(g => g.Key.ToString(), g => g.Count());
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors du regroupement des tâches par statut: {ex.Message}");
            return new Dictionary<string, int>();
        }
    }
}
