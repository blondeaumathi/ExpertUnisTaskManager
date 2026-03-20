using ExpertUnis.Data;
using ExpertUnis.DTOs;
using ExpertUnis.Models;
using Microsoft.EntityFrameworkCore;

namespace ExpertUnis.Services;

/// <summary>
/// Implémentation du service métier pour les clients
/// </summary>
public class ClientService : IClientService
{
    private readonly BusinessDbContext _businessDbContext;
    private readonly ILogger<ClientService> _logger;
    private readonly IUserService _userService;

    public ClientService(BusinessDbContext businessDbContext, ILogger<ClientService> logger, IUserService userService)
    {
        _businessDbContext = businessDbContext;
        _logger = logger;
        _userService = userService;
    }

    /// <summary>
    /// Récupère un client par son ID
    /// </summary>
    public async Task<ClientDto?> GetClientByIdAsync(Guid clientId)
    {
        try
        {
            var client = await _businessDbContext.Clients
                .AsNoTracking()
                .Include(c => c.ClientServices).ThenInclude(cs => cs.Service)
                .Include(c => c.ClientResponsables).ThenInclude(cr => cr.Responsable)
                .FirstOrDefaultAsync(c => c.Id == clientId);

            if (client == null) return null;

            var dtos = await MapClientsToDtoAsync(new List<Client> { client });
            return dtos.FirstOrDefault();
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la récupération du client {clientId}: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Récupère tous les clients avec pagination
    /// </summary>
    public async Task<PaginatedResultDto<ClientDto>> GetAllClientsAsync(int pageNumber = 1, int pageSize = 20)
    {
        try
        {
            var query = _businessDbContext.Clients.AsNoTracking()
                .Include(c => c.ClientServices).ThenInclude(cs => cs.Service)
                .Include(c => c.ClientResponsables).ThenInclude(cr => cr.Responsable);

            var totalCount = await query.CountAsync();

            var clients = await query
                .OrderByDescending(c => c.DateCreation)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var clientDtos = await MapClientsToDtoAsync(clients);

            return new PaginatedResultDto<ClientDto>
            {
                Items = clientDtos,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la récupération des clients: {ex.Message}");
            return new PaginatedResultDto<ClientDto>();
        }
    }

    /// <summary>
    /// Recherche des clients par nom
    /// </summary>
    public async Task<PaginatedResultDto<ClientDto>> SearchClientsAsync(string searchText, int pageNumber = 1, int pageSize = 20)
    {
        try
        {
            var query = _businessDbContext.Clients
                .AsNoTracking()
                .Include(c => c.ClientServices).ThenInclude(cs => cs.Service)
                .Include(c => c.ClientResponsables).ThenInclude(cr => cr.Responsable)
                .Where(c => c.NomSociete.Contains(searchText) ||
                           (c.NomContact != null && c.NomContact.Contains(searchText)) ||
                           (c.PrenomContact != null && c.PrenomContact.Contains(searchText)));

            var totalCount = await query.CountAsync();

            var clients = await query
                .OrderByDescending(c => c.DateCreation)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var clientDtos = await MapClientsToDtoAsync(clients);

            return new PaginatedResultDto<ClientDto>
            {
                Items = clientDtos,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la recherche de clients: {ex.Message}");
            return new PaginatedResultDto<ClientDto>();
        }
    }

    /// <summary>
    /// Crée un nouveau client
    /// </summary>
    public async Task<ClientDto?> CreateClientAsync(CreateClientRequest request)
    {
        try
        {
            var client = new Client
            {
                Id = Guid.NewGuid(),
                NomSociete = request.CompanyName,
                NomContact = request.LastName,
                PrenomContact = request.FirstName,
                NotesInternes = request.Notes,
                Email = request.Email,
                Number = request.Number,
                DateCreation = DateTime.UtcNow
            };

            // Add Services
            if (request.ServiceIds != null && request.ServiceIds.Count > 0)
            {
                foreach (var serviceId in request.ServiceIds)
                {
                    client.ClientServices.Add(new ExpertUnis.Models.ClientService { ClientId = client.Id, ServiceId = serviceId });
                }
            }

            // Add Responsables
            if (request.ResponsibleUserIds != null && request.ResponsibleUserIds.Count > 0)
            {
                foreach (var userId in request.ResponsibleUserIds)
                {
                    client.ClientResponsables.Add(new ClientResponsable { ClientId = client.Id, ResponsableId = userId });
                }
            }

            _businessDbContext.Clients.Add(client);
            await _businessDbContext.SaveChangesAsync();

            return await GetClientByIdAsync(client.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la création du client: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Met à jour un client
    /// </summary>
    public async Task<ClientDto?> UpdateClientAsync(Guid clientId, UpdateClientRequest request)
    {
        try
        {
            var client = await _businessDbContext.Clients
                .Include(c => c.ClientServices)
                .Include(c => c.ClientResponsables)
                .FirstOrDefaultAsync(c => c.Id == clientId);

            if (client == null) return null;

            client.NomSociete = request.CompanyName;
            client.NomContact = request.LastName;
            client.PrenomContact = request.FirstName;
            client.NotesInternes = request.Notes;
            client.Email = request.Email;
            client.Number = request.Number;

            // Sync Services
            _businessDbContext.ClientServices.RemoveRange(client.ClientServices);
            if (request.ServiceIds != null)
            {
                foreach (var serviceId in request.ServiceIds)
                {
                    client.ClientServices.Add(new ExpertUnis.Models.ClientService { ClientId = clientId, ServiceId = serviceId });
                }
            }

            // Sync Responsables
            _businessDbContext.ClientResponsables.RemoveRange(client.ClientResponsables);
            if (request.ResponsibleUserIds != null)
            {
                foreach (var userId in request.ResponsibleUserIds)
                {
                    client.ClientResponsables.Add(new ClientResponsable { ClientId = clientId, ResponsableId = userId });
                }
            }

            _businessDbContext.Clients.Update(client);
            await _businessDbContext.SaveChangesAsync();

            return await GetClientByIdAsync(clientId);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la mise à jour du client {clientId}: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Supprime un client
    /// </summary>
    public async Task<bool> DeleteClientAsync(Guid clientId)
    {
        try
        {
            var client = await _businessDbContext.Clients.FirstOrDefaultAsync(c => c.Id == clientId);
            if (client == null) return false;

            _businessDbContext.Clients.Remove(client);
            await _businessDbContext.SaveChangesAsync();

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la suppression du client {clientId}: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Récupère les clients d'un utilisateur responsable
    /// </summary>
    public async Task<List<ClientDto>> GetClientsByResponsibleUserAsync(string userId)
    {
        try
        {
            var clients = await _businessDbContext.Clients
                .AsNoTracking()
                .Include(c => c.ClientServices).ThenInclude(cs => cs.Service)
                .Include(c => c.ClientResponsables).ThenInclude(cr => cr.Responsable)
                .Where(c => c.ClientResponsables.Any(cr => cr.ResponsableId == userId))
                .ToListAsync();

            return await MapClientsToDtoAsync(clients);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la récupération des clients de l'utilisateur {userId}: {ex.Message}");
            return new List<ClientDto>();
        }
    }

    /// <summary>
    /// Récupère les tâches d'un client
    /// </summary>
    public async Task<List<TacheDto>> GetClientTasksAsync(Guid clientId)
    {
        try
        {
            var tasks = await _businessDbContext.Taches
                .AsNoTracking()
                .Include(t => t.TacheServices).ThenInclude(ts => ts.Service)
                .Include(t => t.TacheResponsables).ThenInclude(tr => tr.Responsable)
                .Where(t => t.ClientId == clientId)
                .OrderByDescending(t => t.Deadline)
                .ToListAsync();

            return tasks.Select(MapTaskToDto).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de la récupération des tâches du client {clientId}: {ex.Message}");
            return new List<TacheDto>();
        }
    }

    /// <summary>
    /// Mappe un Client vers un ClientDto
    /// </summary>
    private ClientDto MapToDto(Client client, int taskCount, Dictionary<string, UserDto>? userCache = null)
    {
        return new ClientDto
        {
            Id = client.Id,
            CompanyName = client.NomSociete,
            LastName = client.NomContact,
            FirstName = client.PrenomContact,
            Services = client.ClientServices?.Select(cs => cs.Service?.Nom ?? cs.ServiceId.ToString()).ToList() ?? new List<string>(),
            ServiceIds = client.ClientServices?.Select(cs => cs.ServiceId).ToList() ?? new List<int>(),
            ResponsibleUserIds = client.ClientResponsables?.Select(cr => cr.ResponsableId).ToList() ?? new List<string>(),
            ResponsibleUserNames = client.ClientResponsables?.Select(cr => 
            {
                if (cr.Responsable != null)
                {
                    return !string.IsNullOrEmpty(cr.Responsable.Name) ? cr.Responsable.Name : cr.Responsable.Email;
                }
                if (userCache != null && userCache.TryGetValue(cr.ResponsableId, out var user))
                {
                    return user.Name ?? user.UserName;
                }
                return cr.ResponsableId;
            }).ToList() ?? new List<string>(),
            Notes = client.NotesInternes,
            Email = client.Email,
            Number = client.Number,
            CreatedAt = client.DateCreation,
            UpdatedAt = null,
            TaskCount = taskCount
        };
    }

    /// <summary>
    /// Helper : mapper les clients en batch
    /// </summary>
    private async Task<List<ClientDto>> MapClientsToDtoAsync(List<Client> clients)
    {
        // Collect IDs of missing users
        var userIds = clients
            .SelectMany(c => c.ClientResponsables)
            .Where(cr => cr.Responsable == null)
            .Select(cr => cr.ResponsableId)
            .Distinct()
            .ToList();

        var userCache = new Dictionary<string, UserDto>();
        if (userIds.Count > 0)
        {
            userCache = await _userService.GetUsersByIdsAsync(userIds);
        }

        return clients.Select(c => MapToDto(c, _businessDbContext.Taches.Count(t => t.ClientId == c.Id), userCache)).ToList();
    }

    /// <summary>
    /// Mappe une Task vers un TacheDto
    /// </summary>
    private TacheDto MapTaskToDto(Tache task)
    {
        var now = DateTime.UtcNow;
        var isOverdue = task.Statut != TacheStatus.Termine && task.Statut != TacheStatus.Archive && now > task.Deadline;
        var daysUntilDeadline = (int)(task.Deadline - now).TotalDays;

        return new TacheDto
        {
            Id = task.Id,
            Title = task.Titre,
            Description = task.CommentaireInterne,
            ClientId = task.ClientId,
            Services = task.TacheServices?.Select(ts => ts.Service?.Nom ?? ts.ServiceId.ToString()).ToList() ?? new List<string>(),
            ServiceIds = task.TacheServices?.Select(ts => ts.ServiceId).ToList() ?? new List<int>(),
            ResponsibleUserIds = task.TacheResponsables?.Select(tr => tr.ResponsableId).ToList() ?? new List<string>(),
            ResponsibleUserNames = task.TacheResponsables?.Select(tr => tr.Responsable != null ? (!string.IsNullOrEmpty(tr.Responsable.Name) ? tr.Responsable.Name : tr.Responsable.Email) : tr.ResponsableId).ToList() ?? new List<string>(),
            CreatedAt = task.DateCreation,
            Deadline = task.Deadline,
            Priority = task.Priorite.ToString(),
            Status = task.Statut.ToString(),
            InternalComment = task.CommentaireInterne,
            UpdatedAt = null,
            CompletedAt = null,
            IsOverdue = isOverdue,
            DaysUntilDeadline = daysUntilDeadline
        };
    }
}
