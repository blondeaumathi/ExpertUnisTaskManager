using Microsoft.EntityFrameworkCore;
using ExpertUnis.Models;

namespace ExpertUnis.Data;

/// <summary>
/// DbContext pour les données métier (PostgreSQL)
/// </summary>
public class BusinessDbContext : DbContext
{
    public BusinessDbContext(DbContextOptions<BusinessDbContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// DbSet pour les clients
    /// </summary>
    public DbSet<Client> Clients { get; set; }

    /// <summary>
    /// DbSet pour les tâches
    /// </summary>
    public DbSet<Tache> Taches { get; set; }

    public DbSet<TacheService> TacheServices { get; set; }
    public DbSet<TacheResponsable> TacheResponsables { get; set; }
    public DbSet<ClientService> ClientServices { get; set; }
    public DbSet<ClientResponsable> ClientResponsables { get; set; }

    /// <summary>
    /// DbSet pour les utilisateurs PostgreSQL
    /// </summary>
    public DbSet<PostgresUser> Users { get; set; }

    /// <summary>
    /// DbSet pour la liaison User / Service
    /// </summary>
    public DbSet<UserServiceUser> UserServices { get; set; }

    /// <summary>
    /// DbSet pour les services
    /// </summary>
    public DbSet<Service> Services { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuration des entités
        modelBuilder.Entity<Client>(entity =>
        {
            entity.ToTable("Clients");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.NomSociete).IsRequired();
            entity.Property(e => e.DateCreation).HasDefaultValueSql("CURRENT_TIMESTAMP");
            
            // Index pour les recherches
            entity.HasIndex(e => e.NomSociete).HasDatabaseName("idx_client_nomsociete");
        });

        modelBuilder.Entity<PostgresUser>(entity =>
        {
            entity.ToTable("User");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Email).IsRequired();
            entity.Property(e => e.Role).IsRequired();
            
            entity.HasIndex(e => e.Email).IsUnique().HasDatabaseName("idx_user_email");
        });

        modelBuilder.Entity<UserServiceUser>(entity =>
        {
            entity.ToTable("UserService");
            entity.HasKey(e => new { e.UserId, e.ServiceId });
            
            entity.HasOne(e => e.User)
                .WithMany(u => u.UserServices)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Service)
                .WithMany()
                .HasForeignKey(e => e.ServiceId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Tache>(entity =>
        {
            entity.ToTable("Taches");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Titre).IsRequired();
            entity.Property(e => e.ClientId).IsRequired();
            entity.Property(e => e.Deadline).IsRequired();
            entity.Property(e => e.DateCreation).HasDefaultValueSql("CURRENT_TIMESTAMP");

            // Relations
            entity.HasOne(e => e.Client)
                .WithMany(c => c.Taches)
                .HasForeignKey(e => e.ClientId)
                .OnDelete(DeleteBehavior.Cascade);

            // Index pour les recherches et filtres
            entity.HasIndex(e => e.ClientId).HasDatabaseName("idx_tache_client_id");
            entity.HasIndex(e => e.Statut).HasDatabaseName("idx_tache_statut");
            entity.HasIndex(e => e.Deadline).HasDatabaseName("idx_tache_deadline");
        });

        modelBuilder.Entity<TacheService>(entity =>
        {
            entity.ToTable("TacheServices");
            entity.HasKey(ts => new { ts.TacheId, ts.ServiceId });

            entity.HasOne(ts => ts.Tache)
                .WithMany(t => t.TacheServices)
                .HasForeignKey(ts => ts.TacheId);

            entity.HasOne(ts => ts.Service)
                .WithMany()
                .HasForeignKey(ts => ts.ServiceId);
        });

        modelBuilder.Entity<TacheResponsable>(entity =>
        {
            entity.ToTable("TacheResponsables");
            entity.HasKey(tr => new { tr.TacheId, tr.ResponsableId });

            entity.HasOne(tr => tr.Tache)
                .WithMany(t => t.TacheResponsables)
                .HasForeignKey(tr => tr.TacheId);

            entity.HasOne(tr => tr.Responsable)
                .WithMany()
                .HasForeignKey(tr => tr.ResponsableId);
        });
        // Client - Service (Many-to-Many)
        modelBuilder.Entity<ClientService>()
            .HasKey(cs => new { cs.ClientId, cs.ServiceId });

        modelBuilder.Entity<ClientService>()
            .HasOne(cs => cs.Client)
            .WithMany(c => c.ClientServices)
            .HasForeignKey(cs => cs.ClientId);

        modelBuilder.Entity<ClientService>()
            .HasOne(cs => cs.Service)
            .WithMany()
            .HasForeignKey(cs => cs.ServiceId);

        // Client - Responsable (Many-to-Many)
        modelBuilder.Entity<ClientResponsable>()
            .HasKey(cr => new { cr.ClientId, cr.ResponsableId });

        modelBuilder.Entity<ClientResponsable>()
            .HasOne(cr => cr.Client)
            .WithMany(c => c.ClientResponsables)
            .HasForeignKey(cr => cr.ClientId);

        modelBuilder.Entity<ClientResponsable>()
            .HasOne(cr => cr.Responsable)
            .WithMany()
            .HasForeignKey(cr => cr.ResponsableId);
    }
}
