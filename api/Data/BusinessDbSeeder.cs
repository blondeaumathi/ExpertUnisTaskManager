using ExpertUnis.Models;
using Microsoft.EntityFrameworkCore;
using TacheStatusEnum = ExpertUnis.Models.TacheStatus;

namespace ExpertUnis.Data;

/// <summary>
/// Classe pour initialiser les données de test de la base de données Business (PostgreSQL)
/// </summary>
public static class BusinessDbSeeder
{
    /// <summary>
    /// Crée les données de test (clients, tasks) pour la démo
    /// </summary>
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        var dbContext = serviceProvider.GetRequiredService<BusinessDbContext>();
        var authContext = serviceProvider.GetRequiredService<AuthDbContext>();

        // 0. Initialiser les Services si vide
        try
        {
            if (!await dbContext.Services.AnyAsync())
            {
                var services = new List<Service>
                {
                    new Service { Nom = "Compta" },
                    new Service { Nom = "Juridique" },
                    new Service { Nom = "Fiscal" },
                    new Service { Nom = "Social" },
                    new Service { Nom = "Autre" }
                };
                await dbContext.Services.AddRangeAsync(services);
                await dbContext.SaveChangesAsync();
                Console.WriteLine($"✅ {services.Count} Services initialisés.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Erreur lors de l'initialisation des Services: {ex.Message}");
            throw;
        }

        // 1. Sync UserServiceUsers and PostgresUsers from Auth DB
        try
        {
            var authUsers = await authContext.Users.ToListAsync();
            var existingUserIds = await dbContext.Users.Select(u => u.Id).ToListAsync();
            var existingEmails = await dbContext.Users.Select(u => u.Email).ToListAsync();
            
            // Get a default service ID (e.g. "Autre" or first one)
            var defaultService = await dbContext.Services.FirstOrDefaultAsync(s => s.Nom == "Autre") 
                                 ?? await dbContext.Services.FirstOrDefaultAsync();
            int defaultServiceId = defaultService?.Id ?? 1;

            int syncCount = 0;
            foreach (var authUser in authUsers)
            {
                try 
                {
                    if (!existingUserIds.Contains(authUser.Id) && !existingEmails.Contains(authUser.Email ?? ""))
                    {
                        var postgresUser = new PostgresUser
                        {
                            Id = authUser.Id,
                            Email = authUser.Email ?? "",
                            Name = authUser.Name ?? authUser.UserName ?? "",
                            Role = authUser.Role,
                            DateCreation = DateTime.UtcNow
                        };
                        
                        dbContext.Users.Add(postgresUser);

                        // Attach to default service in the many-to-many table
                        dbContext.UserServices.Add(new UserServiceUser
                        {
                            UserId = authUser.Id,
                            ServiceId = defaultServiceId,
                            RoleId = authUser.Role
                        });
                        
                        syncCount++;
                        existingUserIds.Add(authUser.Id);
                        existingEmails.Add(authUser.Email ?? "");
                    }
                }
                catch (Exception userEntryEx)
                {
                    Console.WriteLine($"⚠️ Erreur lors de la préparation de la synchro pour {authUser.Email}: {userEntryEx.Message}");
                }
            }

            if (syncCount > 0)
            {
                await dbContext.SaveChangesAsync();
                Console.WriteLine($"✅ {syncCount} nouveaux utilisateurs métier synchronisés");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Erreur lors de la synchro des utilisateurs Business: {ex.Message}");
            // Non-blocking for the rest of seeding
        }

        // Si des clients existent déjà, on ne fait rien
        if (await dbContext.Clients.AnyAsync())
        {
            Console.WriteLine("⏭️  Données Business (Clients/Tasks) déjà présentes");
            return;
        }

        try
        {
            // Trouver admin / collab existants
            var adminUser = await authContext.Users.FirstOrDefaultAsync(u => u.Email == "blondeau.mathis@orange.fr" || u.Role == UserRole.Admin);
            var collabUser = await authContext.Users.FirstOrDefaultAsync(u => u.Email == "collab1@expertunis.fr" || u.Role == UserRole.Collaborateur);

            var adminUserId = adminUser?.Id ?? Guid.NewGuid().ToString(); 
            var collabUserId = collabUser?.Id ?? Guid.NewGuid().ToString();

            // Fallback users si non créés
            if (!await dbContext.Users.AnyAsync(u => u.Id == adminUserId))
            {
                dbContext.Users.Add(new PostgresUser { Id = adminUserId, Email = "admin@expertunis.fr", Name = "Admin Fallback", Role = UserRole.Admin, DateCreation = DateTime.UtcNow });
                dbContext.UserServices.Add(new UserServiceUser { UserId = adminUserId, ServiceId = 1, RoleId = UserRole.Admin }); // 1 = Compta
            }
            if (!await dbContext.Users.AnyAsync(u => u.Id == collabUserId) && collabUserId != adminUserId)
            {
                dbContext.Users.Add(new PostgresUser { Id = collabUserId, Email = "collab@expertunis.fr", Name = "Collab Fallback", Role = UserRole.Collaborateur, DateCreation = DateTime.UtcNow });
                dbContext.UserServices.Add(new UserServiceUser { UserId = collabUserId, ServiceId = 1, RoleId = UserRole.Collaborateur });
            }
            await dbContext.SaveChangesAsync();

            // Créer les clients de test
            var clients = new List<Client>
            {
                new Client
                {
                    Id = Guid.NewGuid(),
                    NomSociete = "Entreprise ABC",
                    NomContact = "Dupont",
                    PrenomContact = "Jean",
                    Email = "contact@abc.com",
                    Number = "+33612345678",
                    NotesInternes = "Client prioritaire",
                    ClientResponsables = new List<ClientResponsable> { new ClientResponsable { ResponsableId = adminUserId } },
                    DateCreation = DateTime.UtcNow
                },
                new Client
                {
                    Id = Guid.NewGuid(),
                    NomSociete = "Société XYZ",
                    NomContact = "Martin",
                    PrenomContact = "Sophie",
                    Email = "contact@xyz.com",
                    Number = "+33687654321",
                    NotesInternes = "Nouveau client",
                    ClientResponsables = new List<ClientResponsable> { new ClientResponsable { ResponsableId = collabUserId } },
                    DateCreation = DateTime.UtcNow
                },
                new Client
                {
                    Id = Guid.NewGuid(),
                    NomSociete = "SARL Express",
                    NomContact = "Lefebvre",
                    PrenomContact = "Luc",
                    Email = "lefebvre@example.com",
                    Number = "+33698765432",
                    NotesInternes = string.Empty,
                    ClientResponsables = new List<ClientResponsable> { new ClientResponsable { ResponsableId = collabUserId } },
                    DateCreation = DateTime.UtcNow
                }
            };

            await dbContext.Clients.AddRangeAsync(clients);
            await dbContext.SaveChangesAsync();
            Console.WriteLine($"✅ {clients.Count} clients créés");

            // Recupération de l'ID du service Compta (assumons 1 s'il vient d'être créé)
            var comptaServiceId = await dbContext.Services.Where(s => s.Nom == "Compta").Select(s => s.Id).FirstOrDefaultAsync();
            if (comptaServiceId == 0) comptaServiceId = 1;
            
            var juridiqueServiceId = await dbContext.Services.Where(s => s.Nom == "Juridique").Select(s => s.Id).FirstOrDefaultAsync();
            if (juridiqueServiceId == 0) juridiqueServiceId = 2;

            var socialServiceId = await dbContext.Services.Where(s => s.Nom == "Social").Select(s => s.Id).FirstOrDefaultAsync();
            if (socialServiceId == 0) socialServiceId = 4;

            // Créer les tâches de test
            var tasks = new List<Tache>
            {
                new Tache
                {
                    Id = Guid.NewGuid(),
                    Titre = "Audit fiscal 2025",
                    CommentaireInterne = "Effectuer l'audit fiscal annuel pour ABC",
                    ClientId = clients[0].Id,
                    TacheServices = new List<TacheService> { new TacheService { ServiceId = comptaServiceId } },
                    TacheResponsables = new List<TacheResponsable> { new TacheResponsable { ResponsableId = collabUserId } },
                    Statut = TacheStatusEnum.EnCours,
                    Priorite = TaskPriority.Haute,
                    Deadline = DateTime.UtcNow.AddDays(7),
                    DateCreation = DateTime.UtcNow
                },
                new Tache
                {
                    Id = Guid.NewGuid(),
                    Titre = "Rédaction contrat commercial",
                    CommentaireInterne = "Contrat de vente entre ABC et XYZ",
                    ClientId = clients[0].Id,
                    TacheServices = new List<TacheService> { new TacheService { ServiceId = juridiqueServiceId } },
                    TacheResponsables = new List<TacheResponsable> { new TacheResponsable { ResponsableId = collabUserId } },
                    Statut = TacheStatusEnum.AFaire,
                    Priorite = TaskPriority.Haute,
                    Deadline = DateTime.UtcNow.AddDays(14),
                    DateCreation = DateTime.UtcNow
                },
                new Tache
                {
                    Id = Guid.NewGuid(),
                    Titre = "Déclaration sociale",
                    CommentaireInterne = "Déclaration DSN mensuelle",
                    ClientId = clients[1].Id,
                    TacheServices = new List<TacheService> { new TacheService { ServiceId = socialServiceId } },
                    TacheResponsables = new List<TacheResponsable> { new TacheResponsable { ResponsableId = collabUserId } },
                    Statut = TacheStatusEnum.AFaire,
                    Priorite = TaskPriority.Normale,
                    Deadline = DateTime.UtcNow.AddDays(3),
                    DateCreation = DateTime.UtcNow
                },
                new Tache
                {
                    Id = Guid.NewGuid(),
                    Titre = "Vérification comptable trimestrielle",
                    CommentaireInterne = "Q1 2025 - Vérification des comptes",
                    ClientId = clients[2].Id,
                    TacheServices = new List<TacheService> { new TacheService { ServiceId = comptaServiceId } },
                    TacheResponsables = new List<TacheResponsable> { new TacheResponsable { ResponsableId = adminUserId } },
                    Statut = TacheStatusEnum.AttenteClient,
                    Priorite = TaskPriority.Normale,
                    Deadline = DateTime.UtcNow.AddDays(21),
                    DateCreation = DateTime.UtcNow.AddDays(-7)
                },
                new Tache
                {
                    Id = Guid.NewGuid(),
                    Titre = "Tâche urgente",
                    CommentaireInterne = "Demande client urgent",
                    ClientId = clients[0].Id,
                    TacheServices = new List<TacheService> { new TacheService { ServiceId = comptaServiceId } },
                    TacheResponsables = new List<TacheResponsable> { new TacheResponsable { ResponsableId = adminUserId } },
                    Statut = TacheStatusEnum.AFaire,
                    Priorite = TaskPriority.Haute,
                    Deadline = DateTime.UtcNow.AddHours(12),
                    DateCreation = DateTime.UtcNow
                },
                new Tache
                {
                    Id = Guid.NewGuid(),
                    Titre = "Tâche complétée",
                    CommentaireInterne = "Exemple de tâche terminée",
                    ClientId = clients[1].Id,
                    TacheServices = new List<TacheService> { new TacheService { ServiceId = juridiqueServiceId } },
                    TacheResponsables = new List<TacheResponsable> { new TacheResponsable { ResponsableId = collabUserId } },
                    Statut = TacheStatusEnum.Termine,
                    Priorite = TaskPriority.Normale,
                    Deadline = DateTime.UtcNow.AddDays(1),
                    DateCreation = DateTime.UtcNow.AddDays(-30)
                }
            };

            await dbContext.Taches.AddRangeAsync(tasks);
            await dbContext.SaveChangesAsync();
            Console.WriteLine($"✅ {tasks.Count} tâches créées");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Erreur lors du seed des données Business: {ex.Message}");
            throw;
        }
    }
}
