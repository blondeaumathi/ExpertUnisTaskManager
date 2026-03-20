using ExpertUnis.DTOs;
using ExpertUnis.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpertUnis.Controllers;

/// <summary>
/// Controller pour la gestion des tâches
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;
    private readonly IExcelExportService _excelExportService;
    private readonly ILogger<TasksController> _logger;

    public TasksController(
        ITaskService taskService, 
        IExcelExportService excelExportService,
        ILogger<TasksController> logger)
    {
        _taskService = taskService;
        _excelExportService = excelExportService;
        _logger = logger;
    }

    /// <summary>
    /// Récupère toutes les tâches avec pagination
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PaginatedResultDto<TacheDto>>>> GetAllTasks(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20)
    {
        try
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 20;

            // apply tenant filtering for non-admins
            string? userId = null;
            string[]? services = null;
            if (!User.IsInRole("Admin"))
            {
                userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                var svcClaim = User.FindFirst("assigned_services")?.Value;
                if (!string.IsNullOrEmpty(svcClaim))
                    services = svcClaim.Split(',', StringSplitOptions.RemoveEmptyEntries);
            }
            var result = await _taskService.GetAllTasksAsync(pageNumber, pageSize, userId, services);
            return Ok(new ApiResponse<PaginatedResultDto<TacheDto>>
            {
                Success = true,
                Data = result
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la récupération des tâches: {ex.Message}");
            return StatusCode(500, new ApiResponse<PaginatedResultDto<TacheDto>>
            {
                Success = false,
                Message = "Erreur serveur"
            });
        }
    }

    /// <summary>
    /// Filtre les tâches selon les critères
    /// </summary>
    [HttpPost("filter")]
    public async Task<ActionResult<ApiResponse<PaginatedResultDto<TacheDto>>>> FilterTasks([FromBody] TaskFilterDto filter)
    {
        try
        {
            // ensure pagination parameters are set
            if (filter.PageNumber < 1) filter.PageNumber = 1;
            if (filter.PageSize < 1 || filter.PageSize > 100) filter.PageSize = 20;

            string? userId = null;
            string[]? services = null;
            if (!User.IsInRole("Admin"))
            {
                userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                var svcClaim = User.FindFirst("assigned_services")?.Value;
                if (!string.IsNullOrEmpty(svcClaim))
                    services = svcClaim.Split(',', StringSplitOptions.RemoveEmptyEntries);
            }
            var result = await _taskService.FilterTasksAsync(filter, userId, services);
            return Ok(new ApiResponse<PaginatedResultDto<TacheDto>>
            {
                Success = true,
                Data = result
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors du filtrage des tâches: {ex.Message}");
            return StatusCode(500, new ApiResponse<PaginatedResultDto<TacheDto>>
            {
                Success = false,
                Message = "Erreur serveur"
            });
        }
    }

    /// <summary>
    /// Récupère une tâche par son ID
    /// </summary>
    [HttpGet("{taskId}")]
    public async Task<ActionResult<ApiResponse<TacheDto>>> GetTaskById(Guid taskId)
    {
        try
        {
            var task = await _taskService.GetTaskByIdAsync(taskId);
            if (task == null)
            {
                return NotFound(new ApiResponse<TacheDto>
                {
                    Success = false,
                    Message = "Tâche non trouvée"
                });
            }

            return Ok(new ApiResponse<TacheDto>
            {
                Success = true,
                Data = task
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la récupération de la tâche: {ex.Message}");
            return StatusCode(500, new ApiResponse<TacheDto>
            {
                Success = false,
                Message = "Erreur serveur"
            });
        }
    }

    /// <summary>
    /// Crée une nouvelle tâche
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin,Collaborateur")]
    public async Task<ActionResult<ApiResponse<TacheDto>>> CreateTask([FromBody] CreateTacheRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse<TacheDto>
                {
                    Success = false,
                    Message = "Données invalides",
                    Errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()
                });
            }

            // Vérification des services assignés (sauf pour les admins)
            if (!User.IsInRole("Admin"))
            {
                var svcClaim = User.FindFirst("assigned_services")?.Value;
                if (string.IsNullOrEmpty(svcClaim))
                {
                    return BadRequest(new ApiResponse<TacheDto>
                    {
                        Success = false,
                        Message = "Aucun service n'a été assigné à votre compte. Contactez un administrateur."
                    });
                }
                
                var assignedServices = svcClaim.Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => s.Trim().ToUpperInvariant())
                    .ToArray();
                
                // Mapping des IDs vers les noms normaux pour la validation
                var idToServiceName = new Dictionary<int, string>
                {
                    { 0, "COMPTA" },
                    { 1, "JURIDIQUE" },
                    { 2, "FISCAL" },
                    { 3, "SOCIAL" },
                    { 4, "CONSEIL" },
                    { 5, "AUDIT" },
                    { 6, "PAIE" }
                };

                foreach (var sid in request.ServiceIds)
                {
                    if (!idToServiceName.TryGetValue(sid, out var serviceName) || !assignedServices.Contains(serviceName))
                    {
                        return BadRequest(new ApiResponse<TacheDto>
                        {
                            Success = false,
                            Message = $"Vous n'êtes pas autorisé à créer des tâches pour le service ID '{sid}'. Services autorisés: {string.Join(", ", assignedServices)}"
                        });
                    }
                }
            }

            var task = await _taskService.CreateTaskAsync(request);
            if (task == null)
            {
                return BadRequest(new ApiResponse<TacheDto>
                {
                    Success = false,
                    Message = "Erreur lors de la création de la tâche"
                });
            }

            return CreatedAtAction(nameof(GetTaskById), new { taskId = task.Id }, new ApiResponse<TacheDto>
            {
                Success = true,
                Data = task,
                Message = "Tâche créée avec succès"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la création de la tâche: {ex.Message}");
            return StatusCode(500, new ApiResponse<TacheDto>
            {
                Success = false,
                Message = "Erreur serveur"
            });
        }
    }

    /// <summary>
    /// Met à jour une tâche
    /// </summary>
    [HttpPut("{taskId}")]
    [Authorize(Roles = "Admin,Collaborateur")]
    public async Task<ActionResult<ApiResponse<TacheDto>>> UpdateTask(Guid taskId, [FromBody] UpdateTacheRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse<TacheDto>
                {
                    Success = false,
                    Message = "Données invalides",
                    Errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()
                });
            }

            var task = await _taskService.UpdateTaskAsync(taskId, request);
            if (task == null)
            {
                return NotFound(new ApiResponse<TacheDto>
                {
                    Success = false,
                    Message = "Tâche non trouvée"
                });
            }

            return Ok(new ApiResponse<TacheDto>
            {
                Success = true,
                Data = task,
                Message = "Tâche mise à jour avec succès"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la mise à jour de la tâche: {ex.Message}");
            return StatusCode(500, new ApiResponse<TacheDto>
            {
                Success = false,
                Message = "Erreur serveur"
            });
        }
    }

    /// <summary>
    /// Met à jour rapidement le statut d'une tâche
    /// </summary>
    [HttpPatch("{taskId}/status")]
    [Authorize(Roles = "Admin,Collaborateur")]
    public async Task<ActionResult<ApiResponse<TacheDto>>> UpdateTaskStatus(Guid taskId, [FromBody] UpdateTaskStatusRequest request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Status))
            {
                return BadRequest(new ApiResponse<TacheDto>
                {
                    Success = false,
                    Message = "Le statut est obligatoire"
                });
            }

            var task = await _taskService.UpdateTaskStatusAsync(taskId, request);
            if (task == null)
            {
                return NotFound(new ApiResponse<TacheDto>
                {
                    Success = false,
                    Message = "Tâche non trouvée"
                });
            }

            return Ok(new ApiResponse<TacheDto>
            {
                Success = true,
                Data = task,
                Message = "Statut de la tâche mis à jour"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la mise à jour du statut: {ex.Message}");
            return StatusCode(500, new ApiResponse<TacheDto>
            {
                Success = false,
                Message = "Erreur serveur"
            });
        }
    }

    /// <summary>
    /// Supprime une tâche
    /// </summary>
    [HttpDelete("{taskId}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse>> DeleteTask(Guid taskId)
    {
        try
        {
            var result = await _taskService.DeleteTaskAsync(taskId);
            if (!result)
            {
                return NotFound(new ApiResponse
                {
                    Success = false,
                    Message = "Tâche non trouvée"
                });
            }

            return Ok(new ApiResponse
            {
                Success = true,
                Message = "Tâche supprimée avec succès"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la suppression de la tâche: {ex.Message}");
            return StatusCode(500, new ApiResponse
            {
                Success = false,
                Message = "Erreur serveur"
            });
        }
    }

    /// <summary>
    /// Récupère les tâches en retard
    /// </summary>
    [HttpGet("alerts/overdue")]
    public async Task<ActionResult<ApiResponse<List<TacheDto>>>> GetOverdueTasks()
    {
        try
        {
            var tasks = await _taskService.GetOverdueTasksAsync();
            return Ok(new ApiResponse<List<TacheDto>>
            {
                Success = true,
                Data = tasks
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la récupération des tâches en retard: {ex.Message}");
            return StatusCode(500, new ApiResponse<List<TacheDto>>
            {
                Success = false,
                Message = "Erreur serveur"
            });
        }
    }

    /// <summary>
    /// Récupère les tâches avec échéance dans 7 jours
    /// </summary>
    [HttpGet("alerts/due-within-7-days")]
    public async Task<ActionResult<ApiResponse<List<TacheDto>>>> GetTasksDueWithin7Days()
    {
        try
        {
            var tasks = await _taskService.GetTasksDueWithin7DaysAsync();
            return Ok(new ApiResponse<List<TacheDto>>
            {
                Success = true,
                Data = tasks
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la récupération des tâches dues dans 7 jours: {ex.Message}");
            return StatusCode(500, new ApiResponse<List<TacheDto>>
            {
                Success = false,
                Message = "Erreur serveur"
            });
        }
    }

    /// <summary>
    /// Récupère les tâches d'un utilisateur
    /// </summary>
    [HttpGet("user/{userId}")]
    public async Task<ActionResult<ApiResponse<List<TacheDto>>>> GetUserTasks(string userId)
    {
        try
        {
            var tasks = await _taskService.GetUserTasksAsync(userId);
            return Ok(new ApiResponse<List<TacheDto>>
            {
                Success = true,
                Data = tasks
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la récupération des tâches de l'utilisateur: {ex.Message}");
            return StatusCode(500, new ApiResponse<List<TacheDto>>
            {
                Success = false,
                Message = "Erreur serveur"
            });
        }
    }

    /// <summary>
    /// Récupère les tâches d'un service
    /// </summary>
    [HttpGet("service/{service}")]
    public async Task<ActionResult<ApiResponse<List<TacheDto>>>> GetServiceTasks(string service)
    {
        try
        {
            var tasks = await _taskService.GetServiceTasksAsync(service);
            return Ok(new ApiResponse<List<TacheDto>>
            {
                Success = true,
                Data = tasks
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la récupération des tâches du service: {ex.Message}");
            return StatusCode(500, new ApiResponse<List<TacheDto>>
            {
                Success = false,
                Message = "Erreur serveur"
            });
        }
    }

    /// <summary>
    /// Exporte les tâches en format Excel
    /// </summary>
    [HttpPost("export/excel")]
    public async Task<IActionResult> ExportTasksToExcel([FromBody] TaskFilterDto filter)
    {
        try
        {
            var tasksResult = await _taskService.FilterTasksAsync(filter);
            var excelBytes = await _excelExportService.ExportTasksToExcelAsync(tasksResult.Items);

            return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Taches.xlsx");
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de l'export Excel: {ex.Message}");
            return StatusCode(500, new ApiResponse
            {
                Success = false,
                Message = "Erreur lors de l'export"
            });
        }
    }
}
