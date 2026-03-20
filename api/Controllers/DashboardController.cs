using ExpertUnis.DTOs;
using ExpertUnis.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpertUnis.Controllers;

/// <summary>
/// Controller pour le dashboard
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;
    private readonly IExcelExportService _excelExportService;
    private readonly ILogger<DashboardController> _logger;

    public DashboardController(
        IDashboardService dashboardService,
        IExcelExportService excelExportService,
        ILogger<DashboardController> logger)
    {
        _dashboardService = dashboardService;
        _excelExportService = excelExportService;
        _logger = logger;
    }

    /// <summary>
    /// Récupère les statistiques globales du dashboard
    /// </summary>
    [HttpGet("stats")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<DashboardStatsDto>>> GetDashboardStats()
    {
        try
        {
            var stats = await _dashboardService.GetDashboardStatsAsync();
            return Ok(new ApiResponse<DashboardStatsDto>
            {
                Success = true,
                Data = stats
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la récupération des statistiques: {ex.Message}");
            return StatusCode(500, new ApiResponse<DashboardStatsDto>
            {
                Success = false,
                Message = "Erreur serveur"
            });
        }
    }

    /// <summary>
    /// Récupère les statistiques du dashboard pour un utilisateur
    /// </summary>
    [HttpGet("stats/user/{userId}")]
    public async Task<ActionResult<ApiResponse<DashboardStatsDto>>> GetDashboardStatsByUser(string userId)
    {
        try
        {
            // if not admin, only allow self
            var callerId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (!User.IsInRole("Admin") && callerId != userId)
            {
                return Forbid();
            }
            var stats = await _dashboardService.GetDashboardStatsByUserAsync(userId);
            return Ok(new ApiResponse<DashboardStatsDto>
            {
                Success = true,
                Data = stats
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la récupération des statistiques utilisateur: {ex.Message}");
            return StatusCode(500, new ApiResponse<DashboardStatsDto>
            {
                Success = false,
                Message = "Erreur serveur"
            });
        }
    }

    /// <summary>
    /// Récupère les tâches urgentes
    /// </summary>
    [HttpGet("urgent-tasks")]
    public async Task<ActionResult<ApiResponse<List<TacheDto>>>> GetUrgentTasks()
    {
        try
        {
            var tasks = await _dashboardService.GetUrgentTasksAsync();
            return Ok(new ApiResponse<List<TacheDto>>
            {
                Success = true,
                Data = tasks
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la récupération des tâches urgentes: {ex.Message}");
            return StatusCode(500, new ApiResponse<List<TacheDto>>
            {
                Success = false,
                Message = "Erreur serveur"
            });
        }
    }

    /// <summary>
    /// Récupère les tâches groupées par service
    /// </summary>
    [HttpGet("tasks-by-service")]
    public async Task<ActionResult<ApiResponse<Dictionary<string, int>>>> GetTasksByService()
    {
        try
        {
            var tasks = await _dashboardService.GetTasksGroupedByServiceAsync();
            return Ok(new ApiResponse<Dictionary<string, int>>
            {
                Success = true,
                Data = tasks
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la récupération des tâches par service: {ex.Message}");
            return StatusCode(500, new ApiResponse<Dictionary<string, int>>
            {
                Success = false,
                Message = "Erreur serveur"
            });
        }
    }

    /// <summary>
    /// Récupère les tâches groupées par responsable
    /// </summary>
    [HttpGet("tasks-by-responsible")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<Dictionary<string, int>>>> GetTasksByResponsible()
    {
        try
        {
            var tasks = await _dashboardService.GetTasksGroupedByResponsibleAsync();
            return Ok(new ApiResponse<Dictionary<string, int>>
            {
                Success = true,
                Data = tasks
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la récupération des tâches par responsable: {ex.Message}");
            return StatusCode(500, new ApiResponse<Dictionary<string, int>>
            {
                Success = false,
                Message = "Erreur serveur"
            });
        }
    }

    /// <summary>
    /// Récupère les tâches groupées par statut
    /// </summary>
    [HttpGet("tasks-by-status")]
    public async Task<ActionResult<ApiResponse<Dictionary<string, int>>>> GetTasksByStatus()
    {
        try
        {
            var tasks = await _dashboardService.GetTasksGroupedByStatusAsync();
            return Ok(new ApiResponse<Dictionary<string, int>>
            {
                Success = true,
                Data = tasks
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la récupération des tâches par statut: {ex.Message}");
            return StatusCode(500, new ApiResponse<Dictionary<string, int>>
            {
                Success = false,
                Message = "Erreur serveur"
            });
        }
    }

    /// <summary>
    /// Exporte les statistiques du dashboard en format Excel
    /// </summary>
    [HttpGet("export/excel")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ExportDashboardToExcel()
    {
        try
        {
            var stats = await _dashboardService.GetDashboardStatsAsync();
            var excelBytes = await _excelExportService.ExportDashboardToExcelAsync(stats);

            return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Dashboard.xlsx");
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de l'export Excel du dashboard: {ex.Message}");
            return StatusCode(500, new ApiResponse
            {
                Success = false,
                Message = "Erreur lors de l'export"
            });
        }
    }
}
