using FluentValidation.TestHelper;
using ExpertUnis.Models;
using ExpertUnis.Validators;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ExpertUnis.Tests;

public class ValidationTests
{
    private readonly ClientValidator _clientValidator = new();
    private readonly TacheValidator _taskValidator = new();
    private readonly UserValidator _userValidator = new();

    #region Client Validation Tests

    [Fact]
    public void ClientValidator_ValidClient_ShouldNotHaveErrors()
    {
        // Arrange
        var client = new Client
        {
            CompanyName = "Entreprise XYZ",
            ResponsibleUserId = "user-123"
        };

        // Act
        var result = _clientValidator.TestValidate(client);

        // Assert
        result.ShouldNotHaveAnyErrors();
    }

    [Fact]
    public void ClientValidator_EmptyCompanyName_ShouldHaveError()
    {
        // Arrange
        var client = new Client
        {
            CompanyName = "",
            ResponsibleUserId = "user-123"
        };

        // Act
        var result = _clientValidator.TestValidate(client);

        // Assert
        result.ShouldHaveValidationErrorFor(c => c.CompanyName)
            .WithErrorMessage("Le nom de l'entreprise est obligatoire");
    }

    [Fact]
    public void ClientValidator_MissingResponsible_ShouldHaveError()
    {
        // Arrange
        var client = new Client
        {
            CompanyName = "Entreprise XYZ",
            ResponsibleUserId = ""
        };

        // Act
        var result = _clientValidator.TestValidate(client);

        // Assert
        result.ShouldHaveValidationErrorFor(c => c.ResponsibleUserId)
            .WithErrorMessage("Un utilisateur responsable doit être assigné");
    }

    [Fact]
    public void ClientValidator_CompanyNameTooLong_ShouldHaveError()
    {
        // Arrange
        var client = new Client
        {
            CompanyName = new string('a', 256),
            ResponsibleUserId = "user-123"
        };

        // Act
        var result = _clientValidator.TestValidate(client);

        // Assert
        result.ShouldHaveValidationErrorFor(c => c.CompanyName);
    }

    #endregion

    #region Task Validation Tests

    [Fact]
    public void TaskValidator_ValidTask_ShouldNotHaveErrors()
    {
        // Arrange
        var task = new Tache
        {
            Title = "Bilan annuel",
            ClientId = Guid.NewGuid(),
            Service = ServiceType.Compta,
            ResponsibleUserId = "user-123",
            Deadline = DateTime.UtcNow.AddDays(30),
            Priority = TaskPriority.Normal,
            Status = TaskStatus.Pending
        };

        // Act
        var result = _taskValidator.TestValidate(task);

        // Assert
        result.ShouldNotHaveAnyErrors();
    }

    [Fact]
    public void TaskValidator_PastDeadline_ShouldHaveError()
    {
        // Arrange
        var task = new Tache
        {
            Title = "Bilan annuel",
            ClientId = Guid.NewGuid(),
            Service = ServiceType.Compta,
            ResponsibleUserId = "user-123",
            Deadline = DateTime.UtcNow.AddDays(-10), // Passée
            Priority = TaskPriority.Normal,
            Status = TaskStatus.Pending
        };

        // Act
        var result = _taskValidator.TestValidate(task);

        // Assert
        result.ShouldHaveValidationErrorFor(t => t.Deadline)
            .WithErrorMessage("La date limite doit être dans le futur");
    }

    [Fact]
    public void TaskValidator_MissingTitle_ShouldHaveError()
    {
        // Arrange
        var task = new Tache
        {
            Title = "",
            ClientId = Guid.NewGuid(),
            Service = ServiceType.Compta,
            ResponsibleUserId = "user-123",
            Deadline = DateTime.UtcNow.AddDays(30)
        };

        // Act
        var result = _taskValidator.TestValidate(task);

        // Assert
        result.ShouldHaveValidationErrorFor(t => t.Title);
    }

    [Fact]
    public void TaskValidator_MissingResponsible_ShouldHaveError()
    {
        // Arrange
        var task = new Tache
        {
            Title = "Bilan annuel",
            ClientId = Guid.NewGuid(),
            Service = ServiceType.Compta,
            ResponsibleUserId = "",
            Deadline = DateTime.UtcNow.AddDays(30)
        };

        // Act
        var result = _taskValidator.TestValidate(task);

        // Assert
        result.ShouldHaveValidationErrorFor(t => t.ResponsibleUserId);
    }

    #endregion

    #region User Validation Tests

    [Fact]
    public void UserValidator_ValidUser_ShouldNotHaveErrors()
    {
        // Arrange
        var user = new User
        {
            UserName = "john.doe",
            Email = "john@example.com",
            Role = UserRole.Collaborateur
        };

        // Act
        var result = _userValidator.TestValidate(user);

        // Assert
        result.ShouldNotHaveAnyErrors();
    }

    [Fact]
    public void UserValidator_InvalidEmail_ShouldHaveError()
    {
        // Arrange
        var user = new User
        {
            UserName = "john.doe",
            Email = "invalid-email",
            Role = UserRole.Collaborateur
        };

        // Act
        var result = _userValidator.TestValidate(user);

        // Assert
        result.ShouldHaveValidationErrorFor(u => u.Email)
            .WithErrorMessage("L'email doit être valide");
    }

    [Fact]
    public void UserValidator_ShortUsername_ShouldHaveError()
    {
        // Arrange
        var user = new User
        {
            UserName = "a",
            Email = "john@example.com",
            Role = UserRole.Collaborateur
        };

        // Act
        var result = _userValidator.TestValidate(user);

        // Assert
        result.ShouldHaveValidationErrorFor(u => u.UserName);
    }

    #endregion
}

public class DashboardServiceTests
{
    [Fact]
    public void CountOverdueTasks_WithMultipleTasks_ShouldReturnCorrectCount()
    {
        // Arrange
        var now = DateTime.UtcNow;
        var tasks = new List<Tache>
        {
            new() { Id = Guid.NewGuid(), Deadline = now.AddDays(-5), Status = TaskStatus.Pending }, // En retard
            new() { Id = Guid.NewGuid(), Deadline = now.AddDays(-2), Status = TaskStatus.InProgress }, // En retard
            new() { Id = Guid.NewGuid(), Deadline = now.AddDays(10), Status = TaskStatus.Pending }, // OK
            new() { Id = Guid.NewGuid(), Deadline = now.AddDays(-3), Status = TaskStatus.Completed } // Complétée
        };

        // Act
        var overdueCount = tasks.Count(t => 
            t.Status != TaskStatus.Completed && 
            t.Status != TaskStatus.Cancelled && 
            t.Deadline < now);

        // Assert
        Assert.Equal(2, overdueCount);
    }

    [Fact]
    public void CountTasksDueWithin7Days_ShouldReturnCorrectCount()
    {
        // Arrange
        var now = DateTime.UtcNow;
        var tasks = new List<Tache>
        {
            new() { Id = Guid.NewGuid(), Deadline = now.AddDays(3), Status = TaskStatus.Pending }, // OK
            new() { Id = Guid.NewGuid(), Deadline = now.AddDays(7), Status = TaskStatus.InProgress }, // OK
            new() { Id = Guid.NewGuid(), Deadline = now.AddDays(10), Status = TaskStatus.Pending }, // Non
            new() { Id = Guid.NewGuid(), Deadline = now.AddDays(2), Status = TaskStatus.Completed } // Complétée
        };

        // Act
        var count = tasks.Count(t => 
            t.Status != TaskStatus.Completed && 
            t.Status != TaskStatus.Cancelled && 
            t.Deadline >= now && 
            t.Deadline <= now.AddDays(7));

        // Assert
        Assert.Equal(2, count);
    }

    public class TaskServiceTests
    {
        private readonly DbContextOptions<BusinessDbContext> _options;
        private readonly BusinessDbContext _context;
        private readonly TaskService _service;
        private readonly Mock<IUserService> _dummyUserService = new();

        public TaskServiceTests()
        {
            _options = new DbContextOptionsBuilder<BusinessDbContext>()
                .UseInMemoryDatabase(databaseName: "TaskServiceTests")
                .Options;
            _context = new BusinessDbContext(_options);
            _service = new TaskService(_context, new Mock<ILogger<TaskService>>().Object, _dummyUserService.Object);
        }

        [Fact]
        public async Task FilterTasksAsync_NonAdmin_ShouldRestrictByUserAndServices()
        {
            // arrange: three tasks, one belongs to user, one to allowed service, one to neither
            var userId = "u1";
            await _context.Tasks.AddRangeAsync(new[] {
                new Tache { Id = Guid.NewGuid(), ResponsibleUserId = userId, Service = ServiceType.Compta, Deadline = DateTime.UtcNow.AddDays(1) },
                new Tache { Id = Guid.NewGuid(), ResponsibleUserId = "u2", Service = ServiceType.Juridique, Deadline = DateTime.UtcNow.AddDays(2) },
                new Tache { Id = Guid.NewGuid(), ResponsibleUserId = "u3", Service = ServiceType.Social, Deadline = DateTime.UtcNow.AddDays(3) }
            });
            await _context.SaveChangesAsync();

            var filter = new TaskFilterDto { PageNumber = 1, PageSize = 10 };
            var result = await _service.FilterTasksAsync(filter, currentUserId: userId, allowedServices: new[] { "Juridique" });

            Assert.Equal(2, result.TotalCount);
            Assert.All(result.Items, t => Assert.True(t.ResponsibleUserId == userId || t.Service == "Juridique"));
        }
    }

    [Fact]
    public void GroupTasksByService_ShouldReturnCorrectGrouping()
    {
        // Arrange
        var tasks = new List<Tache>
        {
            new() { Id = Guid.NewGuid(), Service = ServiceType.Compta },
            new() { Id = Guid.NewGuid(), Service = ServiceType.Compta },
            new() { Id = Guid.NewGuid(), Service = ServiceType.Juridique },
            new() { Id = Guid.NewGuid(), Service = ServiceType.Social },
            new() { Id = Guid.NewGuid(), Service = ServiceType.Compta }
        };

        // Act
        var grouped = tasks.GroupBy(t => t.Service)
            .ToDictionary(g => g.Key.ToString(), g => g.Count());

        // Assert
        Assert.Equal(3, grouped["Compta"]);
        Assert.Equal(1, grouped["Juridique"]);
        Assert.Equal(1, grouped["Social"]);
    }
}
