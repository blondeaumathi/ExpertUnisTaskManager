using ExpertUnis.DTOs;
using ExpertUnis.Models;

namespace ExpertUnis.Services;

/// <summary>
/// Interface pour la logique métier des utilisateurs
/// </summary>
public interface IUserService
{
    Task<UserDto?> GetUserByIdAsync(string userId);
    Task<List<UserDto>> GetAllUsersAsync();
    Task<UserDto?> CreateUserAsync(CreateUserRequest request);
    Task<UserDto?> UpdateUserAsync(string userId, UpdateUserRequest request);
    Task<bool> DeleteUserAsync(string userId);
    Task<List<UserDto>> GetUsersByRoleAsync(string role);
    Task<UserDto?> GetUserByEmailAsync(string email);
    Task<Dictionary<string, UserDto>> GetUsersByIdsAsync(IEnumerable<string> userIds);
    Task<bool> ResetPasswordAsync(string userId, string newPassword);
}

/// <summary>
/// Interface pour la logique métier des clients
/// </summary>
public interface IClientService
{
    Task<ClientDto?> GetClientByIdAsync(Guid clientId);
    Task<PaginatedResultDto<ClientDto>> GetAllClientsAsync(int pageNumber = 1, int pageSize = 20);
    Task<PaginatedResultDto<ClientDto>> SearchClientsAsync(string searchText, int pageNumber = 1, int pageSize = 20);
    Task<ClientDto?> CreateClientAsync(CreateClientRequest request);
    Task<ClientDto?> UpdateClientAsync(Guid clientId, UpdateClientRequest request);
    Task<bool> DeleteClientAsync(Guid clientId);
    Task<List<ClientDto>> GetClientsByResponsibleUserAsync(string userId);
    Task<List<TacheDto>> GetClientTasksAsync(Guid clientId);
}

/// <summary>
/// Interface pour la logique métier des tâches
/// </summary>
public interface ITaskService
{
    Task<TacheDto?> GetTaskByIdAsync(Guid taskId);
    // page/service-level filtering, optionnellement restreint à un utilisateur/services
    Task<PaginatedResultDto<TacheDto>> GetAllTasksAsync(int pageNumber = 1, int pageSize = 20, string? currentUserId = null, string[]? allowedServices = null);
    Task<PaginatedResultDto<TacheDto>> FilterTasksAsync(TaskFilterDto filter, string? currentUserId = null, string[]? allowedServices = null);
    Task<TacheDto?> CreateTaskAsync(CreateTacheRequest request);
    Task<TacheDto?> UpdateTaskAsync(Guid taskId, UpdateTacheRequest request);
    Task<TacheDto?> UpdateTaskStatusAsync(Guid taskId, UpdateTaskStatusRequest request);
    Task<bool> DeleteTaskAsync(Guid taskId);
    Task<List<TacheDto>> GetOverdueTasksAsync();
    Task<List<TacheDto>> GetTasksDueWithin7DaysAsync();
    Task<List<TacheDto>> GetUserTasksAsync(string userId);
    Task<List<TacheDto>> GetServiceTasksAsync(string service);
    Task<List<TacheDto>> MapTasksToDtoAsync(List<Tache> tasks);
}

/// <summary>
/// Interface pour la logique du dashboard
/// </summary>
public interface IDashboardService
{
    Task<DashboardStatsDto> GetDashboardStatsAsync();
    Task<DashboardStatsDto> GetDashboardStatsByUserAsync(string userId);
    Task<List<TacheDto>> GetUrgentTasksAsync();
    Task<Dictionary<string, int>> GetTasksGroupedByServiceAsync();
    Task<Dictionary<string, int>> GetTasksGroupedByResponsibleAsync();
    Task<Dictionary<string, int>> GetTasksGroupedByStatusAsync();
}

/// <summary>
/// Interface pour l'export Excel
/// </summary>
public interface IExcelExportService
{
    Task<byte[]> ExportTasksToExcelAsync(List<TacheDto> tasks, string fileName = "Taches.xlsx");
    Task<byte[]> ExportClientsToExcelAsync(List<ClientDto> clients, string fileName = "Clients.xlsx");
    Task<byte[]> ExportDashboardToExcelAsync(DashboardStatsDto stats, string fileName = "Dashboard.xlsx");
}

/// <summary>
/// Interface pour le service d'authentification
/// </summary>
public interface IAuthService
{
    Task<LoginResponse?> LoginAsync(LoginRequest request);
    Task<LoginResponse?> RefreshTokenAsync(string refreshToken);

    /// <summary>
    /// Retourne les informations d'un utilisateur pour /auth/me
    /// </summary>
    Task<UserDto?> GetUserDtoByIdAsync(string userId);

    /// <summary>
    /// Invalide le refresh token d'un utilisateur (logout)
    /// </summary>
    Task<bool> InvalidateRefreshTokenAsync(string userId);

    string GenerateJwtToken(User user, List<string>? services = null);
    string GenerateRefreshToken();
}
