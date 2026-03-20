using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ExpertUnis.Models;

namespace ExpertUnis.Data;

/// <summary>
/// DbContext pour l'authentification et la gestion des utilisateurs (SQL Server)
/// </summary>
public class AuthDbContext : IdentityDbContext<User>
{
    public AuthDbContext(DbContextOptions<AuthDbContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// Table Login simple (4 colonnes)
    /// </summary>
    public DbSet<LoginTable> LoginTable { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        if (!options.IsConfigured)
        {
            // Fallback pour les migrations au design-time
            options.UseSqlServer("Server=127.0.0.1,1433;Database=ExpertUnisAuth;User Id=sa;Password=StrongSQLPassword123!@#;Encrypt=True;TrustServerCertificate=True;");
        }
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Configuration de la table Login
        builder.Entity<LoginTable>(entity =>
        {
            entity.ToTable("Login");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Name).IsRequired().HasMaxLength(64).HasColumnName("Name");
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(64).HasColumnName("FirstName");
            entity.Property(e => e.Password).IsRequired().HasColumnName("Password");
        });

        // Configuration supplémentaire pour User (Identity)
        builder.Entity<User>(entity =>
        {
            entity.ToTable("AspNetUsers");
            entity.HasKey(e => e.Id);
        });
    }
}
