using ExpertUnis.DTOs;
using ExpertUnis.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpertUnis.Controllers;

/// <summary>
/// Controller pour la gestion des clients
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ClientsController : ControllerBase
{
    private readonly IClientService _clientService;
    private readonly ILogger<ClientsController> _logger;

    public ClientsController(IClientService clientService, ILogger<ClientsController> logger)
    {
        _clientService = clientService;
        _logger = logger;
    }

    /// <summary>
    /// Récupère tous les clients avec pagination
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PaginatedResultDto<ClientDto>>>> GetAllClients(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20)
    {
        try
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 20;

            var result = await _clientService.GetAllClientsAsync(pageNumber, pageSize);
            return Ok(new ApiResponse<PaginatedResultDto<ClientDto>>
            {
                Success = true,
                Data = result
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la récupération des clients: {ex.Message}");
            return StatusCode(500, new ApiResponse<PaginatedResultDto<ClientDto>>
            {
                Success = false,
                Message = "Erreur serveur"
            });
        }
    }

    /// <summary>
    /// Recherche des clients par nom
    /// </summary>
    [HttpGet("search")]
    public async Task<ActionResult<ApiResponse<PaginatedResultDto<ClientDto>>>> SearchClients(
        [FromQuery] string searchText,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(searchText))
            {
                return BadRequest(new ApiResponse<PaginatedResultDto<ClientDto>>
                {
                    Success = false,
                    Message = "Le texte de recherche est obligatoire"
                });
            }

            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 20;

            var result = await _clientService.SearchClientsAsync(searchText, pageNumber, pageSize);
            return Ok(new ApiResponse<PaginatedResultDto<ClientDto>>
            {
                Success = true,
                Data = result
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la recherche de clients: {ex.Message}");
            return StatusCode(500, new ApiResponse<PaginatedResultDto<ClientDto>>
            {
                Success = false,
                Message = "Erreur serveur"
            });
        }
    }

    /// <summary>
    /// Récupère un client par son ID
    /// </summary>
    [HttpGet("{clientId}")]
    public async Task<ActionResult<ApiResponse<ClientDto>>> GetClientById(Guid clientId)
    {
        try
        {
            var client = await _clientService.GetClientByIdAsync(clientId);
            if (client == null)
            {
                return NotFound(new ApiResponse<ClientDto>
                {
                    Success = false,
                    Message = "Client non trouvé"
                });
            }

            return Ok(new ApiResponse<ClientDto>
            {
                Success = true,
                Data = client
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la récupération du client: {ex.Message}");
            return StatusCode(500, new ApiResponse<ClientDto>
            {
                Success = false,
                Message = "Erreur serveur"
            });
        }
    }

    /// <summary>
    /// Crée un nouveau client
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin,Collaborateur")]
    public async Task<ActionResult<ApiResponse<ClientDto>>> CreateClient([FromBody] CreateClientRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse<ClientDto>
                {
                    Success = false,
                    Message = "Données invalides",
                    Errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()
                });
            }

            var client = await _clientService.CreateClientAsync(request);
            if (client == null)
            {
                return BadRequest(new ApiResponse<ClientDto>
                {
                    Success = false,
                    Message = "Erreur lors de la création du client"
                });
            }

            return CreatedAtAction(nameof(GetClientById), new { clientId = client.Id }, new ApiResponse<ClientDto>
            {
                Success = true,
                Data = client,
                Message = "Client créé avec succès"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la création du client: {ex.Message}");
            return StatusCode(500, new ApiResponse<ClientDto>
            {
                Success = false,
                Message = "Erreur serveur"
            });
        }
    }

    /// <summary>
    /// Met à jour un client
    /// </summary>
    [HttpPut("{clientId}")]
    [Authorize(Roles = "Admin,Collaborateur")]
    public async Task<ActionResult<ApiResponse<ClientDto>>> UpdateClient(Guid clientId, [FromBody] UpdateClientRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse<ClientDto>
                {
                    Success = false,
                    Message = "Données invalides",
                    Errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()
                });
            }

            var client = await _clientService.UpdateClientAsync(clientId, request);
            if (client == null)
            {
                return NotFound(new ApiResponse<ClientDto>
                {
                    Success = false,
                    Message = "Client non trouvé"
                });
            }

            return Ok(new ApiResponse<ClientDto>
            {
                Success = true,
                Data = client,
                Message = "Client mis à jour avec succès"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la mise à jour du client: {ex.Message}");
            return StatusCode(500, new ApiResponse<ClientDto>
            {
                Success = false,
                Message = "Erreur serveur"
            });
        }
    }

    /// <summary>
    /// Supprime un client
    /// </summary>
    [HttpDelete("{clientId}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse>> DeleteClient(Guid clientId)
    {
        try
        {
            var result = await _clientService.DeleteClientAsync(clientId);
            if (!result)
            {
                return NotFound(new ApiResponse
                {
                    Success = false,
                    Message = "Client non trouvé"
                });
            }

            return Ok(new ApiResponse
            {
                Success = true,
                Message = "Client supprimé avec succès"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la suppression du client: {ex.Message}");
            return StatusCode(500, new ApiResponse
            {
                Success = false,
                Message = "Erreur serveur"
            });
        }
    }

    /// <summary>
    /// Récupère les tâches d'un client
    /// </summary>
    [HttpGet("{clientId}/tasks")]
    public async Task<ActionResult<ApiResponse<List<TacheDto>>>> GetClientTasks(Guid clientId)
    {
        try
        {
            var tasks = await _clientService.GetClientTasksAsync(clientId);
            return Ok(new ApiResponse<List<TacheDto>>
            {
                Success = true,
                Data = tasks
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la récupération des tâches du client: {ex.Message}");
            return StatusCode(500, new ApiResponse<List<TacheDto>>
            {
                Success = false,
                Message = "Erreur serveur"
            });
        }
    }

    /// <summary>
    /// Récupère les clients d'un utilisateur responsable
    /// </summary>
    [HttpGet("responsible/{userId}")]
    public async Task<ActionResult<ApiResponse<List<ClientDto>>>> GetClientsByResponsibleUser(string userId)
    {
        try
        {
            var clients = await _clientService.GetClientsByResponsibleUserAsync(userId);
            return Ok(new ApiResponse<List<ClientDto>>
            {
                Success = true,
                Data = clients
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la récupération des clients: {ex.Message}");
            return StatusCode(500, new ApiResponse<List<ClientDto>>
            {
                Success = false,
                Message = "Erreur serveur"
            });
        }
    }
}
