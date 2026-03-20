using ExpertUnis.DTOs;
using ExpertUnis.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpertUnis.Controllers;

/// <summary>
/// Controller pour l'authentification
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    /// <summary>
    /// Authentifie un utilisateur et retourne un token JWT
    /// </summary>
    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<LoginResponse>>> Login([FromBody] LoginRequest request)
    {
        try
        {
            // Debug log pour voir l'email reçu
            _logger.LogInformation($"Tentative de connexion - Email reçu: '{request.Email}'");
            
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse<LoginResponse>
                {
                    Success = false,
                    Message = "Données invalides",
                    Errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()
                });
            }

            var result = await _authService.LoginAsync(request);
            if (result == null)
            {
                return Unauthorized(new ApiResponse<LoginResponse>
                {
                    Success = false,
                    Message = "Email ou mot de passe incorrect"
                });
            }

            // Set refresh token in HttpOnly cookie for security
            SetRefreshTokenCookie(result.RefreshToken);

            return Ok(new ApiResponse<LoginResponse>
            {
                Success = true,
                Data = result,
                Message = "Connexion réussie"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la connexion: {ex.Message}");
            return StatusCode(500, new ApiResponse<LoginResponse>
            {
                Success = false,
                Message = "Erreur serveur"
            });
        }
    }

    /// <summary>
    /// Renouvelle un token JWT
    /// </summary>
    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<LoginResponse>>> RefreshToken()
    {
        try
        {
            // le refresh token est désormais lu depuis le cookie HttpOnly, pas depuis le corps
            var cookieToken = Request.Cookies["refreshToken"];
            if (string.IsNullOrEmpty(cookieToken))
            {
                return BadRequest(new ApiResponse<LoginResponse>
                {
                    Success = false,
                    Message = "Refresh token manquant"
                });
            }

            var loginResp = await _authService.RefreshTokenAsync(cookieToken);
            if (loginResp == null)
            {
                return Unauthorized(new ApiResponse<LoginResponse>
                {
                    Success = false,
                    Message = "Refresh token invalide"
                });
            }

            // Set new refresh token in HttpOnly cookie
            SetRefreshTokenCookie(loginResp.RefreshToken);

            return Ok(new ApiResponse<LoginResponse>
            {
                Success = true,
                Data = loginResp,
                Message = "Token renouvelé"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors du renouvellement du token: {ex.Message}");
            return StatusCode(500, new ApiResponse<LoginResponse>
            {
                Success = false,
                Message = "Erreur serveur"
            });
        }
    }

    /// <summary>
    /// Retourne l'utilisateur courant à partir du JWT
    /// </summary>
    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<UserDto>>> Me()
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (userId == null)
        {
            return Unauthorized(new ApiResponse<UserDto> { Success = false, Message = "Utilisateur non authentifié" });
        }

        var user = await _authService.GetUserDtoByIdAsync(userId);
        if (user == null)
            return NotFound(new ApiResponse<UserDto> { Success = false, Message = "Utilisateur introuvable" });

        return Ok(new ApiResponse<UserDto> { Success = true, Data = user });
    }

    /// <summary>
    /// Déconnexion: supprime le refresh token
    /// </summary>
    [HttpPost("logout")]
    [Authorize]
    public async Task<ActionResult<ApiResponse>> Logout()
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (userId == null)
            return Unauthorized(new ApiResponse { Success = false, Message = "Utilisateur non authentifié" });

        var success = await _authService.InvalidateRefreshTokenAsync(userId);
        if (!success)
            return StatusCode(500, new ApiResponse { Success = false, Message = "Impossible de déconnecter" });

        // Clear refresh token from cookie
        Response.Cookies.Delete("refreshToken");

        return Ok(new ApiResponse { Success = true, Message = "Déconnexion effectuée" });
    }

    /// <summary>
    /// Setter pour le refresh token en tant que cookie HttpOnly
    /// </summary>
    private void SetRefreshTokenCookie(string refreshToken)
    {
        var isDevelopment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development";
        
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = !isDevelopment, // Only secure in production
            SameSite = SameSiteMode.Lax, // Lax is generally safer for localhost dev
            Expires = DateTimeOffset.UtcNow.AddDays(7)
        };

        Response.Cookies.Append("refreshToken", refreshToken, cookieOptions);
    }
}
