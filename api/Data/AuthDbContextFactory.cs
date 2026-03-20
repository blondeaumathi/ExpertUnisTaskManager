using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ExpertUnis.Data;

/// <summary>
/// Factory pour les migrations au design-time (EF Core CLI)
/// </summary>
public class AuthDbContextFactory : IDesignTimeDbContextFactory<AuthDbContext>
{
    public AuthDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AuthDbContext>();
        optionsBuilder.UseSqlServer(
            "Server=127.0.0.1,1433;Database=ExpertUnisAuth;User Id=sa;Password=StrongSQLPassword123!@#;Encrypt=True;TrustServerCertificate=True;",
            b => b.MigrationsAssembly("ExpertUnis"));

        return new AuthDbContext(optionsBuilder.Options);
    }
}
