using ExpertUnis.Data;
using ExpertUnis.Models;
using ExpertUnis.Services;
using Microsoft.EntityFrameworkCore;

namespace ExpertUnis.BackgroundServices;

/// <summary>
/// Service de fond pour envoyer des alertes sur les tâches
/// </summary>
public class TaskAlertBackgroundService : IHostedService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<TaskAlertBackgroundService> _logger;
    private Timer? _timer;
    private const int CheckIntervalHours = 24; // Vérification quotidienne

    public TaskAlertBackgroundService(IServiceProvider serviceProvider, ILogger<TaskAlertBackgroundService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Service d'alerte des tâches démarré");

        // Exécuter immédiatement au démarrage, puis toutes les 24 heures
        _timer = new Timer(ExecuteTask, null, TimeSpan.Zero, TimeSpan.FromHours(CheckIntervalHours));

        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Service d'alerte des tâches arrêté");
        _timer?.Dispose();
        return Task.CompletedTask;
    }

    private void ExecuteTask(object? state)
    {
        try
        {
            _logger.LogInformation("Vérification des alertes de tâches ({UtcNow})", DateTime.UtcNow);
            
            using (var scope = _serviceProvider.CreateScope())
            {
                var businessDbContext = scope.ServiceProvider.GetRequiredService<BusinessDbContext>();
                var authDbContext = scope.ServiceProvider.GetRequiredService<AuthDbContext>();
                var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();
                CheckAndAlertTasks(businessDbContext, authDbContext, emailService).Wait();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la vérification des alertes: {ex.Message}");
        }
    }

    private async Task CheckAndAlertTasks(BusinessDbContext businessDbContext, AuthDbContext authDbContext, IEmailService emailService)
    {
        var now = DateTime.UtcNow;
        var tasks = await businessDbContext.Taches
            .AsNoTracking()
            .Include(t => t.TacheResponsables)
            .Include(t => t.TacheServices).ThenInclude(ts => ts.Service)
            .Where(t => t.Statut != TacheStatus.Termine && t.Statut != TacheStatus.Archive)
            .ToListAsync();

        // J-7
        var tasksIn7Days = tasks.Where(t => 
            t.Deadline >= now.AddDays(6) && 
            t.Deadline <= now.AddDays(8)).ToList();

        if (tasksIn7Days.Count > 0)
        {
            await SendEmailAlertsAsync(tasksIn7Days, "Due7Days", authDbContext, emailService);
            _logger.LogInformation($"[J-7] {tasksIn7Days.Count} alertes envoyées pour tâches avec échéance dans 7 jours");
        }

        // J-3
        var tasksIn3Days = tasks.Where(t => 
            t.Deadline >= now.AddDays(2) && 
            t.Deadline <= now.AddDays(4)).ToList();

        if (tasksIn3Days.Count > 0)
        {
            await SendEmailAlertsAsync(tasksIn3Days, "Due3Days", authDbContext, emailService);
            _logger.LogInformation($"[J-3] {tasksIn3Days.Count} alertes envoyées pour tâches avec échéance dans 3 jours");
        }

        // En retard
        var overdueTasks = tasks.Where(t => t.Deadline < now).ToList();

        if (overdueTasks.Count > 0)
        {
            await SendEmailAlertsAsync(overdueTasks, "Overdue", authDbContext, emailService);
            _logger.LogInformation($"[RETARD] {overdueTasks.Count} alertes envoyées pour tâches en retard");
        }
    }

    /// <summary>
    /// Envoie des alertes par email groupées par responsable
    /// </summary>
    private async Task SendEmailAlertsAsync(List<Tache> tasks, string alertType, AuthDbContext authDbContext, IEmailService emailService)
    {
        try
        {
            // Grouper par responsable (une tâche peut en avoir plusieurs)
            var tasksByResponsible = tasks
                .SelectMany(t => t.TacheResponsables.Select(tr => new { Task = t, tr.ResponsableId }))
                .GroupBy(x => x.ResponsableId)
                .ToList();

            if (tasksByResponsible.Count == 0)
            {
                _logger.LogWarning("Aucune tâche avec responsable trouvée pour l'alerte {AlertType}", alertType);
                return;
            }

            // Récupérer les users/emails
            var userIds = tasksByResponsible.Select(g => g.Key).ToList();
            var users = await authDbContext.Users
                .Where(u => userIds.Contains(u.Id))
                .ToListAsync();

            var userDict = users.ToDictionary(u => u.Id, u => u.Email);

            // Envoyer par groupe de responsable
            foreach (var group in tasksByResponsible)
            {
                if (group.Key != null && userDict.TryGetValue(group.Key, out var email) && !string.IsNullOrEmpty(email))
                {
                    var groupedTasks = group.Select(x => x.Task).ToList();
                    var result = await emailService.SendBulkTaskAlertsAsync(groupedTasks, 
                        new Dictionary<string, string> { { email, group.Key } }, alertType);

                    _logger.LogInformation("Alerte {AlertType} envoyée à {Email} ({TaskCount} tâche(s))", 
                        alertType, email, groupedTasks.Count);
                }
                else
                {
                    _logger.LogWarning("Email introuvable pour l'utilisateur {UserId}", group.Key);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de l'envoi des alertes email ({alertType}): {ex.Message}");
        }
    }
}
