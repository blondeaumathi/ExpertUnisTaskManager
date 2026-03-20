using ExpertUnis.Data;
using ExpertUnis.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Data.Common;

namespace ExpertUnis.Controllers;

/// <summary>
/// Controller pour la gestion des services
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ServicesController : ControllerBase
{
    private readonly BusinessDbContext _businessDbContext;
    private readonly ILogger<ServicesController> _logger;

    public ServicesController(BusinessDbContext businessDbContext, ILogger<ServicesController> logger)
    {
        _businessDbContext = businessDbContext;
        _logger = logger;
    }

    /// <summary>
    /// Récupère la liste de tous les services
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<ServiceDto>>>> GetAllServices()
    {
        try
        {
            var services = await _businessDbContext.Services
                .AsNoTracking()
                .OrderBy(s => s.Nom)
                .Select(s => new ServiceDto
                {
                    Id = s.Id,
                    Nom = s.Nom
                })
                .ToListAsync();

            return Ok(new ApiResponse<List<ServiceDto>>
            {
                Success = true,
                Data = services
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la récupération des services: {ex.Message}");
            return StatusCode(500, new ApiResponse<List<ServiceDto>>
            {
                Success = false,
                Message = "Erreur serveur lors de la récupération des services"
            });
        }
    }
}
