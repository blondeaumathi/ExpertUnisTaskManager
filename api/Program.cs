using ExpertUnis.Data;
using ExpertUnis.Models;
using ExpertUnis.Services;
using ExpertUnis.BackgroundServices;
using ExpertUnis.Validators;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.AspNetCore.Identity;


var builder = WebApplication.CreateBuilder(args);

// Fix for PostgreSQL DateTime issue
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

// Configuration
var configuration = builder.Configuration;
var jwtSettings = configuration.GetSection("JwtSettings");

// Database Contexts
builder.Services.AddDbContext<AuthDbContext>(options =>
    options.UseSqlServer(configuration.GetConnectionString("AuthDbConnection"))
);

builder.Services.AddDbContext<BusinessDbContext>(options =>
    options.UseNpgsql(configuration.GetConnectionString("BusinessDbConnection"))
);

// Identity Configuration
builder.Services.AddIdentity<User, IdentityRole>(options => {
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<AuthDbContext>()
.AddDefaultTokenProviders();

// JWT Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["SecretKey"])),
        ValidateIssuer = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidateAudience = true,
        ValidAudience = jwtSettings["Audience"],
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

// FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<ClientValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<TacheValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<UserValidator>();

// Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IClientService, ExpertUnis.Services.ClientService>();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IExcelExportService, ExcelExportService>();
builder.Services.AddScoped<IEmailService, EmailService>();

// Background Services
builder.Services.AddHostedService<TaskAlertBackgroundService>();

// Controllers
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "ExpertUnis API",
        Version = "v1",
        Description = "API REST pour le dashboard de suivi des tâches du cabinet"
    });

    // JWT in Swagger
    var securityScheme = new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "JWT Authorization header using the Bearer scheme."
    };

    options.AddSecurityDefinition("Bearer", securityScheme);
    options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] { }
        }
    });
});

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });

    options.AddPolicy("AllowFrontend", builder =>
    {
        builder.WithOrigins("http://localhost", "http://localhost:80", "http://localhost:5173")
               .AllowAnyMethod()
               .AllowAnyHeader()
               .AllowCredentials();
    });
});

var app = builder.Build();

// Database Initialization
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    
    try
    {
        logger.LogInformation("🔄 Initialisation de la base de données...");
        
        var authDbContext = services.GetRequiredService<AuthDbContext>();
        var businessDbContext = services.GetRequiredService<BusinessDbContext>();
        
        // Migrate Auth DB
        try
        {
            logger.LogInformation("📝 Application des migrations AuthDbContext...");
            authDbContext.Database.Migrate();
            logger.LogInformation("✅ AuthDbContext migré avec succès");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "❌ Erreur lors de la migration AuthDbContext");
        }

        // Migrate Business DB
        try
        {
            logger.LogInformation("📝 Application des migrations BusinessDbContext...");
            businessDbContext.Database.Migrate();
            logger.LogInformation("✅ BusinessDbContext migré avec succès");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "❌ Erreur lors de la migration BusinessDbContext");
        }

        // Seed initial data only if not already present
        try
        {
            logger.LogInformation("🌱 Seeding des données initiales...");
            await DbSeeder.InitializeAsync(services);
            logger.LogInformation("✅ Utilisateurs créés avec succès");
            
            await BusinessDbSeeder.InitializeAsync(services);
            logger.LogInformation("✅ Données métier créées avec succès");
        }
        catch (Exception seedEx)
        {
            logger.LogWarning(seedEx, "⚠️  Erreur lors du seeding (tables peuvent déjà exister)");
        }
        
        logger.LogInformation("✅ Base de données initialisée avec succès");
    }
    catch (Exception ex)
    {
        var logger2 = services.GetRequiredService<ILogger<Program>>();
        logger2.LogError(ex, "❌ Erreur générale lors de l'initialisation de la base de données");
        logger2.LogWarning("⚠️  L'application continue malgré l'erreur de base de données");
    }
}

// Configure middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "ExpertUnis API v1");
    });
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
app.UseCors("AllowFrontend");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
// Endpoint de santé pour le frontend
app.MapGet("/api/health", () => Results.Ok(new { status = "Healthy" }));

app.Run();
