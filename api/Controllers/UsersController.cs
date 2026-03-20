using ExpertUnis.DTOs;
using ExpertUnis.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpertUnis.Controllers;

/// <summary>
/// Controller pour la gestion des utilisateurs
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ILogger<UsersController> _logger;
    private readonly IServiceProvider _serviceProvider;

    public UsersController(IUserService userService, ILogger<UsersController> logger, IServiceProvider serviceProvider)
    {
        _userService = userService;
        _logger = logger;
        _serviceProvider = serviceProvider;
    }

    /// <summary>
    /// Récupère tous les utilisateurs
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Admin,Collaborateur")]
    public async Task<ActionResult<ApiResponse<List<UserDto>>>> GetAllUsers()
    {
        try
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(new ApiResponse<List<UserDto>>
            {
                Success = true,
                Data = users,
                Message = $"{users.Count} utilisateur(s) récupérés"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la récupération des utilisateurs: {ex.Message}");
            return StatusCode(500, new ApiResponse<List<UserDto>>
            {
                Success = false,
                Message = "Erreur serveur"
            });
        }
    }

    /// <summary>
    /// Récupère un utilisateur par son ID
    /// </summary>
    [HttpGet("{userId}")]
    public async Task<ActionResult<ApiResponse<UserDto>>> GetUserById(string userId)
    {
        try
        {
            var user = await _userService.GetUserByIdAsync(userId);
            if (user == null)
            {
                return NotFound(new ApiResponse<UserDto>
                {
                    Success = false,
                    Message = "Utilisateur non trouvé"
                });
            }

            return Ok(new ApiResponse<UserDto>
            {
                Success = true,
                Data = user
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la récupération de l'utilisateur: {ex.Message}");
            return StatusCode(500, new ApiResponse<UserDto>
            {
                Success = false,
                Message = "Erreur serveur"
            });
        }
    }

    /// <summary>
    /// Crée un nouvel utilisateur
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<UserDto>>> CreateUser([FromBody] CreateUserRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse<UserDto>
                {
                    Success = false,
                    Message = "Données invalides",
                    Errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()
                });
            }

            var user = await _userService.CreateUserAsync(request);
            if (user == null)
            {
                return BadRequest(new ApiResponse<UserDto>
                {
                    Success = false,
                    Message = "Erreur lors de la création de l'utilisateur"
                });
            }

            return CreatedAtAction(nameof(GetUserById), new { userId = user.Id }, new ApiResponse<UserDto>
            {
                Success = true,
                Data = user,
                Message = "Utilisateur créé avec succès"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la création de l'utilisateur: {ex.Message}");
            return StatusCode(500, new ApiResponse<UserDto>
            {
                Success = false,
                Message = "Erreur serveur"
            });
        }
    }

    /// <summary>
    /// Met à jour un utilisateur
    /// </summary>
    [HttpPut("{userId}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<UserDto>>> UpdateUser(string userId, [FromBody] UpdateUserRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse<UserDto>
                {
                    Success = false,
                    Message = "Données invalides",
                    Errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()
                });
            }

            var user = await _userService.UpdateUserAsync(userId, request);
            if (user == null)
            {
                return NotFound(new ApiResponse<UserDto>
                {
                    Success = false,
                    Message = "Utilisateur non trouvé"
                });
            }

            return Ok(new ApiResponse<UserDto>
            {
                Success = true,
                Data = user,
                Message = "Utilisateur mis à jour avec succès"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la mise à jour de l'utilisateur: {ex.Message}");
            return StatusCode(500, new ApiResponse<UserDto>
            {
                Success = false,
                Message = "Erreur serveur"
            });
        }
    }

    /// <summary>
    /// Supprime un utilisateur (soft delete)
    /// </summary>
    [HttpDelete("{userId}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse>> DeleteUser(string userId)
    {
        try
        {
            var result = await _userService.DeleteUserAsync(userId);
            if (!result)
            {
                return NotFound(new ApiResponse
                {
                    Success = false,
                    Message = "Utilisateur non trouvé"
                });
            }

            return Ok(new ApiResponse
            {
                Success = true,
                Message = "Utilisateur supprimé avec succès"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la suppression de l'utilisateur: {ex.Message}");
            return StatusCode(500, new ApiResponse
            {
                Success = false,
                Message = "Erreur serveur"
            });
        }
    }

    /// <summary>
    /// Récupère les utilisateurs par rôle
    /// </summary>
    [HttpGet("role/{role}")]
    [Authorize(Roles = "Admin,Collaborateur")]
    public async Task<ActionResult<ApiResponse<List<UserDto>>>> GetUsersByRole(string role)
    {
        try
        {
            var users = await _userService.GetUsersByRoleAsync(role);
            return Ok(new ApiResponse<List<UserDto>>
            {
                Success = true,
                Data = users,
                Message = $"{users.Count} utilisateur(s) avec le rôle '{role}' récupérés"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la récupération des utilisateurs par rôle: {ex.Message}");
            return StatusCode(500, new ApiResponse<List<UserDto>>
            {
                Success = false,
                Message = "Erreur serveur"
            });
        }
    }

    /// <summary>
    /// Récupère un utilisateur par email
    /// </summary>
    [HttpGet("email/{email}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<UserDto>>> GetUserByEmail(string email)
    {
        try
        {
            var user = await _userService.GetUserByEmailAsync(email);
            if (user == null)
            {
                return NotFound(new ApiResponse<UserDto>
                {
                    Success = false,
                    Message = "Utilisateur non trouvé"
                });
            }

            return Ok(new ApiResponse<UserDto>
            {
                Success = true,
                Data = user
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la récupération de l'utilisateur par email: {ex.Message}");
            return StatusCode(500, new ApiResponse<UserDto>
            {
                Success = false,
                Message = "Erreur serveur"
            });
        }
    }

    /// <summary>
    /// Réinitialise le mot de passe d'un utilisateur
    /// </summary>
    [HttpPost("{userId}/reset-password")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse>> ResetPassword(string userId, [FromBody] ResetPasswordRequest request)
    {
        try
        {
            var result = await _userService.ResetPasswordAsync(userId, request.NewPassword);
            if (!result)
            {
                return BadRequest(new ApiResponse
                {
                    Success = false,
                    Message = "Erreur lors de la réinitialisation du mot de passe"
                });
            }

            return Ok(new ApiResponse
            {
                Success = true,
                Message = "Mot de passe réinitialisé avec succès"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors du reset password: {ex.Message}");
            return StatusCode(500, new ApiResponse
            {
                Success = false,
                Message = "Erreur serveur"
            });
        }
    }
}
