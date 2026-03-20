using Microsoft.AspNetCore.Identity;
using ExpertUnis.Models;
using Microsoft.EntityFrameworkCore;

namespace ExpertUnis.Data;

/// <summary>
/// Classe pour initialiser les données de test de la base de données
/// </summary>
public static class DbSeeder
{
    /// <summary>
    /// Crée les utilisateurs de test pour développement/démo
    /// </summary>
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        var userManager = serviceProvider.GetRequiredService<UserManager<User>>();
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        // Créer les rôles
        var roles = new[] { "Admin", "Collaborateur" };
        foreach (var roleName in roles)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
                Console.WriteLine($"✅ Rôle '{roleName}' créé");
            }
        }

        // Utilisateurs de test
        var users = new List<(string Email, string Name, UserRole Role, string Password, string? Services)>
        {
            ("blondeau.mathis@orange.fr", "Blondeau Mathis", UserRole.Admin, "Azerty@123", "Compta,Juridique,Social"),
            ("collab1@expertunis.fr", "Collaborateur Compta", UserRole.Collaborateur, "P@ssw0rd!", "Compta"),
            ("collab2@expertunis.fr", "Collaborateur Juridique", UserRole.Collaborateur, "P@ssw0rd!", "Juridique"),
            ("collab3@expertunis.fr", "Collaborateur Social", UserRole.Collaborateur, "P@ssw0rd!", "Social"),
            ("demo@expertunis.fr", "Utilisateur Démo", UserRole.Collaborateur, "P@ssw0rd!", "Compta,Juridique"),
        };

        foreach (var (email, name, role, password, services) in users)
        {
            var existingUser = await userManager.FindByEmailAsync(email);
            if (existingUser != null)
            {
                Console.WriteLine($"⏭️  Utilisateur {email} existe déjà");
                continue;
            }

            var user = new User
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                NormalizedEmail = email.ToUpperInvariant(),
                NormalizedUserName = email.ToUpperInvariant(),
                Name = name,
                Role = role,
                AssignedServices = services?.ToUpperInvariant(),
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var result = await userManager.CreateAsync(user, password);
            if (result.Succeeded)
            {
                // Assigner le rôle
                var roleResult = await userManager.AddToRoleAsync(user, role.ToString());
                if (roleResult.Succeeded)
                {
                    Console.WriteLine($"✅ Utilisateur {email} ({role}) créé avec succès");
                }
                else
                {
                    Console.WriteLine($"❌ Erreur d'assignation de rôle pour {email}: {string.Join(", ", roleResult.Errors.Select(e => e.Description))}");
                }
            }
            else
            {
                Console.WriteLine($"❌ Erreur création utilisateur {email}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }
        }

        // Créer la table Login avec un utilisateur
        var authDbContext = serviceProvider.GetRequiredService<AuthDbContext>();
        var existingLogin = await authDbContext.LoginTable.FirstOrDefaultAsync(l => l.Email.ToLower() == "blondeau.mathis@orange.fr");
        
        if (existingLogin == null)
        {
            var hasher = new PasswordHasher<LoginTable>();
            var loginEntry = new LoginTable
            {
                Name = "Blondeau",
                FirstName = "Mathis",
                Email = "blondeau.mathis@orange.fr"
            };
            
            // Hachage du mot de passe
            loginEntry.Password = hasher.HashPassword(loginEntry, "Azerty@123");
            
            authDbContext.LoginTable.Add(loginEntry);
            await authDbContext.SaveChangesAsync();
            Console.WriteLine($"✅ Table Login créée avec l'email {loginEntry.Email}");
        }
    }
}
