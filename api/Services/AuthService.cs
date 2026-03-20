using ExpertUnis.DTOs;
using ExpertUnis.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;
using System.Text;

namespace ExpertUnis.Services;

/// <summary>
/// Implémentation du service d'authentification JWT
/// </summary>
public class AuthService : IAuthService
{
    private readonly IConfiguration _configuration;
    private readonly IUserService _userService;
    private readonly ILogger<AuthService> _logger;
    private readonly UserManager<User> _userManager;

    public AuthService(IConfiguration configuration, IUserService userService, ILogger<AuthService> logger, UserManager<User> userManager)
    {
        _configuration = configuration;
        _userService = userService;
        _logger = logger;
        _userManager = userManager;
    }

    /// <summary>
    /// Authentifie un utilisateur et retourne un token JWT
    /// </summary>
    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        try
        {
            // retrieve user from identity store
            var identityUser = await _userManager.FindByEmailAsync(request.Email);
            if (identityUser == null)
            {
                _logger.LogWarning($"Tentative de connexion avec un email inexistant: {request.Email}");
                return null;
            }

            // check password
            var passwordValid = await _userManager.CheckPasswordAsync(identityUser, request.Password);
            if (!passwordValid)
            {
                _logger.LogWarning($"Mot de passe incorrect pour {request.Email}");
                return null;
            }

            // update last login
            identityUser.LastLoginAt = DateTime.UtcNow;

            // fetch services from postgres
            var userFromPostgres = await _userService.GetUserByIdAsync(identityUser.Id);
            var services = userFromPostgres?.Services ?? new List<string>();

            // generate tokens
            var token = GenerateJwtToken(identityUser, services);
            var refreshToken = GenerateRefreshToken();

            // persist refresh token with expiry (e.g. 7 days)
            identityUser.RefreshToken = refreshToken;
            identityUser.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
            await _userManager.UpdateAsync(identityUser);

            // map to dto for response
            var userDto = userFromPostgres ?? new UserDto
            {
                Id = identityUser.Id,
                UserName = identityUser.UserName,
                Email = identityUser.Email,
                Role = identityUser.Role.ToString(),
                AssignedServices = identityUser.AssignedServices,
                CreatedAt = identityUser.CreatedAt,
                IsActive = identityUser.IsActive,
                LastLoginAt = identityUser.LastLoginAt
            };

            return new LoginResponse
            {
                Token = token,
                RefreshToken = refreshToken,
                User = userDto
            };
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de l'authentification: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Renouvelle un token JWT
    /// </summary>
    public async Task<LoginResponse?> RefreshTokenAsync(string refreshToken)
    {
        try
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.RefreshToken == refreshToken);
            if (user == null || user.RefreshTokenExpiryTime == null || user.RefreshTokenExpiryTime < DateTime.UtcNow)
            {
                _logger.LogWarning("Refresh token invalide ou expiré");
                return null;
            }

            var userFromPostgres = await _userService.GetUserByIdAsync(user.Id);
            var services = userFromPostgres?.Services ?? new List<string>();

            var newJwt = GenerateJwtToken(user, services);
            var newRefresh = GenerateRefreshToken();

            user.RefreshToken = newRefresh;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
            await _userManager.UpdateAsync(user);

            var userDto = userFromPostgres ?? new UserDto
            {
                Id = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                Role = user.Role.ToString(),
                AssignedServices = user.AssignedServices,
                CreatedAt = user.CreatedAt,
                IsActive = user.IsActive,
                LastLoginAt = user.LastLoginAt
            };

            return new LoginResponse
            {
                Token = newJwt,
                RefreshToken = newRefresh,
                User = userDto
            };
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors du renouvellement du token: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Génère un token JWT
    /// </summary>
    public string GenerateJwtToken(User user, List<string>? services = null)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");
        var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]));
        var credentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

        var claims = new List<System.Security.Claims.Claim>
        {
            new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.NameIdentifier, user.Id),
            new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Name, user.UserName),
            new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Email, user.Email),
            new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Role, user.Role.ToString())
        };

        // ajouter la liste des services assignés dans le token (utile pour les filtrages côté API)
        if (services != null && services.Any())
        {
            claims.Add(new System.Security.Claims.Claim("assigned_services", string.Join(",", services)));
        }
        else if (!string.IsNullOrEmpty(user.AssignedServices))
        {
            claims.Add(new System.Security.Claims.Claim("assigned_services", user.AssignedServices));
        }

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(int.Parse(jwtSettings["ExpirationMinutes"])),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    /// <summary>
    /// Génère un refresh token
    /// </summary>
    public string GenerateRefreshToken()
    {
        var randomNumber = new byte[64];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }
    }

    /// <summary>
    /// Récupère un utilisateur DTO à partir de son id
    /// </summary>
    public async Task<UserDto?> GetUserDtoByIdAsync(string userId)
    {
        return await _userService.GetUserByIdAsync(userId);
    }

    /// <summary>
    /// Supprime le refresh token de l'utilisateur (logout)
    /// </summary>
    public async Task<bool> InvalidateRefreshTokenAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return false;
        user.RefreshToken = null;
        user.RefreshTokenExpiryTime = null;
        var result = await _userManager.UpdateAsync(user);
        return result.Succeeded;
    }
}
