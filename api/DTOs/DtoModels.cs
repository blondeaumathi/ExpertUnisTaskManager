namespace ExpertUnis.DTOs;
 
public class ServiceDto
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
}

/// <summary>
/// DTO pour l'authentification
/// </summary>
public class LoginRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public UserDto User { get; set; } = new();
}

/// <summary>
/// DTO User
/// </summary>
public class UserDto
{
    public string Id { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string? Name { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string? AssignedServices { get; set; }
    public List<int> ServiceIds { get; set; } = new();
    public List<string> Services { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public bool IsActive { get; set; }
    public DateTime? LastLoginAt { get; set; }
}

public class CreateUserRequest
{
    public string UserName { get; set; } = string.Empty;
    public string? Name { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Role { get; set; } = "Collaborateur";
    public string? AssignedServices { get; set; }
    public List<int> ServiceIds { get; set; } = new();
}

public class UpdateUserRequest
{
    public string Email { get; set; } = string.Empty;
    public string? Name { get; set; }
    public string? Role { get; set; }
    public string? AssignedServices { get; set; }
    public List<int> ServiceIds { get; set; } = new();
    public bool? IsActive { get; set; }
}

public class ResetPasswordRequest
{
    public string NewPassword { get; set; } = string.Empty;
}

/// <summary>
/// DTO Client
/// </summary>
public class ClientDto
{
    public Guid Id { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string? LastName { get; set; }
    public string? FirstName { get; set; }
    public List<string> Services { get; set; } = new();
    public List<int> ServiceIds { get; set; } = new();
    public List<string> ResponsibleUserIds { get; set; } = new();
    public List<string> ResponsibleUserNames { get; set; } = new();
    public string? Notes { get; set; }
    public string? Email { get; set; }
    public string? Number { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? ResponsibleUserName { get; set; } // Backward compatibility
    public int TaskCount { get; set; }
}

public class CreateClientRequest
{
    public string CompanyName { get; set; } = string.Empty;
    public string? LastName { get; set; }
    public string? FirstName { get; set; }
    public List<int> ServiceIds { get; set; } = new();
    public List<string> ResponsibleUserIds { get; set; } = new();
    public string? Notes { get; set; }
    public string? Email { get; set; }
    public string? Number { get; set; }
}

public class UpdateClientRequest
{
    public string CompanyName { get; set; } = string.Empty;
    public string? LastName { get; set; }
    public string? FirstName { get; set; }
    public List<int> ServiceIds { get; set; } = new();
    public List<string> ResponsibleUserIds { get; set; } = new();
    public string? Notes { get; set; }
    public string? Email { get; set; }
    public string? Number { get; set; }
}

/// <summary>
/// DTO Task
/// </summary>
public class TacheDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid ClientId { get; set; }
    public string? ClientName { get; set; }
    public string? Service { get; set; } // Backward compatibility
    public List<string> Services { get; set; } = new();
    public List<int> ServiceIds { get; set; } = new();
    public List<string> ResponsibleUserIds { get; set; } = new();
    public string? ResponsibleUserName { get; set; } // Backward compatibility
    public List<string> ResponsibleUserNames { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public DateTime Deadline { get; set; }
    public string Priority { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? InternalComment { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public bool IsOverdue { get; set; }
    public int DaysUntilDeadline { get; set; }
}

public class CreateTacheRequest
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid ClientId { get; set; }
    public List<int> ServiceIds { get; set; } = new();
    public List<string> ResponsibleUserIds { get; set; } = new();
    public DateTime Deadline { get; set; }
    public string Priority { get; set; } = "Normal";
    public string? InternalComment { get; set; }
}

public class UpdateTacheRequest
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid ClientId { get; set; }
    public List<int> ServiceIds { get; set; } = new();
    public List<string> ResponsibleUserIds { get; set; } = new();
    public DateTime Deadline { get; set; }
    public string Priority { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? InternalComment { get; set; }
}

public class UpdateTaskStatusRequest
{
    public string Status { get; set; } = string.Empty;
    public string? InternalComment { get; set; }
}

/// <summary>
/// DTO Dashboard
/// </summary>
public class DashboardStatsDto
{
    public int TotalTasksInProgress { get; set; }
    public int OverdueTasks { get; set; }
    public int TasksDueWithin7Days { get; set; }
    public int CompletedTasksThisMonth { get; set; }
    public Dictionary<string, int> TasksByService { get; set; } = new();
    public Dictionary<string, int> TasksByResponsible { get; set; } = new();
    public Dictionary<string, int> TasksByStatus { get; set; } = new();
    public List<TacheDto> UrgentTasks { get; set; } = new();
}

public class TaskFilterDto
{
    public string? Service { get; set; }
    public string? Status { get; set; }
    public string? ResponsibleUserId { get; set; }
    public Guid? ClientId { get; set; }
    public DateTime? DeadlineFrom { get; set; }
    public DateTime? DeadlineTo { get; set; }
    public string? SearchText { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public class PaginatedResultDto<T>
{
    public List<T> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    public bool HasNextPage => PageNumber < TotalPages;
    public bool HasPreviousPage => PageNumber > 1;
}

public class ApiResponse<T>
{
    public bool Success { get; set; } = true;
    public T? Data { get; set; }
    public string? Message { get; set; }
    public List<string>? Errors { get; set; }
}

public class ApiResponse
{
    public bool Success { get; set; } = true;
    public string? Message { get; set; }
    public List<string>? Errors { get; set; }
}
