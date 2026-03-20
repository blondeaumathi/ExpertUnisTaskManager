using ExpertUnis.Data;
using ExpertUnis.DTOs;
using ExpertUnis.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace ExpertUnis.Services;

/// <summary>
/// Implémentation du service métier pour les utilisateurs
/// </summary>
public class UserService : IUserService
{
    private readonly AuthDbContext _authDbContext;
    private readonly BusinessDbContext _businessDbContext;
    private readonly ILogger<UserService> _logger;
    private readonly UserManager<User> _userManager;

    public UserService(
        AuthDbContext authDbContext, 
        BusinessDbContext businessDbContext, 
        ILogger<UserService> logger,
        UserManager<User> userManager)
    {
        _authDbContext = authDbContext;
        _businessDbContext = businessDbContext;
        _logger = logger;
        _userManager = userManager;
    }

    /// <summary>
    /// Récupère un utilisateur par son ID
    /// </summary>
    public async Task<UserDto?> GetUserByIdAsync(string userId)
    {
        try
        {
            var user = await _authDbContext.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null) return null;
            
            var serviceIds = await _businessDbContext.UserServices
                .Where(us => us.UserId == userId)
                .Select(us => us.ServiceId)
                .ToListAsync();
                
            var serviceNames = await _businessDbContext.UserServices
                .Where(us => us.UserId == userId)
                .Include(us => us.Service)
                .Select(us => us.Service.Nom)
                .ToListAsync();

            return MapToDto(user, serviceIds, serviceNames);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la récupération de l'utilisateur {userId}: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Récupère tous les utilisateurs
    /// </summary>
    public async Task<List<UserDto>> GetAllUsersAsync()
    {
        try
        {
            var users = await _authDbContext.Users.ToListAsync();
            // Deduplicate by email to handle any dirty data in DB
            var userDtos = new List<UserDto>();
            foreach (var user in users)
            {
                var serviceIds = await _businessDbContext.UserServices
                    .Where(us => us.UserId == user.Id)
                    .Select(us => us.ServiceId)
                    .ToListAsync();
                    
                var serviceNames = await _businessDbContext.UserServices
                    .Where(us => us.UserId == user.Id)
                    .Include(us => us.Service)
                    .Select(us => us.Service.Nom)
                    .ToListAsync();

                var dto = MapToDto(user, serviceIds, serviceNames);
                if (dto != null) userDtos.Add(dto);
            }
            return userDtos;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la récupération de tous les utilisateurs: {ex.Message}");
            return new List<UserDto>();
        }
    }

    /// <summary>
    /// Crée un nouvel utilisateur
    /// </summary>
    public async Task<UserDto?> CreateUserAsync(CreateUserRequest request)
    {
        try
        {
            if (!Enum.TryParse<UserRole>(request.Role, out var userRole))
                userRole = UserRole.Collaborateur;
            
            var user = new User
            {
                UserName = request.UserName,
                NormalizedUserName = request.UserName.ToUpperInvariant(),
                Email = request.Email,
                NormalizedEmail = request.Email.ToUpperInvariant(),
                Name = !string.IsNullOrWhiteSpace(request.Name) ? request.Name : request.UserName,
                EmailConfirmed = true, // Created by admin
                Role = userRole,
                AssignedServices = request.AssignedServices,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            var result = await _userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                _logger.LogError($"Erreur Identity lors de la création de l'utilisateur {request.Email}: {errors}");
                return null;
            }

            // Assign Role in Identity
            await _userManager.AddToRoleAsync(user, userRole.ToString());

            var userId = user.Id;

            // Sync with Business Database
            try 
            {
                var postgresUser = new PostgresUser
                {
                    Id = userId,
                    Email = request.Email,
                    Name = !string.IsNullOrWhiteSpace(request.Name) ? request.Name : request.UserName,
                    Role = userRole,
                    DateCreation = DateTime.UtcNow
                };
                
                _businessDbContext.Users.Add(postgresUser);

                if (request.ServiceIds != null && request.ServiceIds.Any())
                {
                    foreach (var serviceId in request.ServiceIds)
                    {
                        _businessDbContext.UserServices.Add(new UserServiceUser
                        {
                            UserId = userId,
                            ServiceId = serviceId,
                            RoleId = userRole
                        });
                    }
                }
                
                await _businessDbContext.SaveChangesAsync();
            }
            catch (Exception bEx)
            {
                _logger.LogError($"Erreur lors de la synchro PostgreSQL pour l'utilisateur (ID: {userId}): {bEx.Message}");
                // Inconsistency logged but user exists in Identity
            }

            return MapToDto(user);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur technique lors de la création de l'utilisateur: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Met à jour un utilisateur
    /// </summary>
    public async Task<UserDto?> UpdateUserAsync(string userId, UpdateUserRequest request)
    {
        try
        {
            var user = await _authDbContext.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null) return null;

            user.Email = request.Email;
            user.NormalizedEmail = request.Email.ToUpperInvariant();
            
            if (!string.IsNullOrWhiteSpace(request.Name))
                user.Name = request.Name;
                
            UserRole newRole = 0;
            if (!string.IsNullOrWhiteSpace(request.Role) && Enum.TryParse<UserRole>(request.Role, out var roleEnum))
            {
                user.Role = roleEnum;
                newRole = roleEnum;
            }

            if (request.AssignedServices != null)
                user.AssignedServices = request.AssignedServices;
            if (request.IsActive.HasValue)
                user.IsActive = request.IsActive.Value;

            _authDbContext.Users.Update(user);
            await _authDbContext.SaveChangesAsync();

            // Sync with Business Database
            try 
            {
                var postgresUser = await _businessDbContext.Users.FirstOrDefaultAsync(u => u.Id == userId);
                if (postgresUser != null)
                {
                    postgresUser.Email = request.Email;
                    if (!string.IsNullOrWhiteSpace(request.Name))
                        postgresUser.Name = request.Name;

                    _businessDbContext.Users.Update(postgresUser);

                    // Update Services
                    if (request.ServiceIds != null)
                    {
                        var existingServices = await _businessDbContext.UserServices
                            .Where(us => us.UserId == userId)
                            .ToListAsync();
                        
                        _businessDbContext.UserServices.RemoveRange(existingServices);

                        foreach (var serviceId in request.ServiceIds)
                        {
                            _businessDbContext.UserServices.Add(new UserServiceUser
                            {
                                UserId = userId,
                                ServiceId = serviceId,
                                RoleId = newRole != 0 ? newRole : postgresUser.Role
                            });
                        }
                    }

                    await _businessDbContext.SaveChangesAsync();
                }
            }
            catch (Exception bEx)
            {
                _logger.LogError($"Erreur lors de la synchro update UserServiceUser (ID: {userId}): {bEx.Message}");
            }

            return await GetUserByIdAsync(user.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la mise à jour de l'utilisateur {userId}: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Supprime un utilisateur
    /// </summary>
    public async Task<bool> DeleteUserAsync(string userId)
    {
        try
        {
            var user = await _authDbContext.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null) return false;

            user.IsActive = false; // Soft delete
            _authDbContext.Users.Update(user);
            await _authDbContext.SaveChangesAsync();
            
            // On ne hard-delete pas le UserServiceUser pour conserver l'historique des tâches en PostgreSQL.
            _logger.LogInformation($"Utilisateur {userId} soft-deleted. UserServiceUser conservé pour l'historique PostgreSQL.");

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la suppression de l'utilisateur {userId}: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Récupère les utilisateurs par rôle
    /// </summary>
    public async Task<List<UserDto>> GetUsersByRoleAsync(string role)
    {
        try
        {
            if (!Enum.TryParse<UserRole>(role, out var userRole))
                return new List<UserDto>();

            var users = await _authDbContext.Users
                .Where(u => u.Role == userRole && u.IsActive)
                .ToListAsync();

            return users.Select(u => MapToDto(u)).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la récupération des utilisateurs par rôle: {ex.Message}");
            return new List<UserDto>();
        }
    }

    /// <summary>
    /// Récupère un utilisateur par email
    /// </summary>
    public async Task<UserDto?> GetUserByEmailAsync(string email)
    {
        try
        {
            var user = await _authDbContext.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null) return null;
            return await GetUserByIdAsync(user.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la récupération de l'utilisateur par email: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Récupère plusieurs utilisateurs par leurs IDs (batch query pour éviter N+1)
    /// </summary>
    public async Task<Dictionary<string, UserDto>> GetUsersByIdsAsync(IEnumerable<string> userIds)
    {
        try
        {
            var users = await _authDbContext.Users
                .Where(u => userIds.Contains(u.Id))
                .ToListAsync();

            return users
                .Where(u => u != null)
                .ToDictionary(u => u.Id, u => MapToDto(u)!)
                .Where(kvp => kvp.Value != null)
                .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la récupération des utilisateurs par IDs: {ex.Message}");
            return new Dictionary<string, UserDto>();
        }
    }

    /// <summary>
    /// Réinitialise le mot de passe d'un utilisateur
    /// </summary>
    public async Task<bool> ResetPasswordAsync(string userId, string newPassword)
    {
        try
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return false;

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, newPassword);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                _logger.LogError($"Erreur lors du reset password de l'utilisateur {userId}: {errors}");
                return false;
            }

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur technique lors du reset password de l'utilisateur {userId}: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Mappe un User vers un UserDto
    /// </summary>
    private UserDto? MapToDto(User? user, List<int>? serviceIds = null, List<string>? serviceNames = null)
    {
        if (user == null) return null;

        return new UserDto
        {
            Id = user.Id,
            UserName = user.UserName,
            Name = user.Name,
            Email = user.Email,
            Role = user.Role.ToString(),
            AssignedServices = user.AssignedServices,
            ServiceIds = serviceIds ?? new List<int>(),
            Services = serviceNames ?? new List<string>(),
            CreatedAt = user.CreatedAt,
            IsActive = user.IsActive,
            LastLoginAt = user.LastLoginAt
        };
    }
}
