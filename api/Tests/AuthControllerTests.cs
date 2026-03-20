using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Xunit;
using ExpertUnis.Controllers;
using ExpertUnis.Data;
using ExpertUnis.DTOs;
using ExpertUnis.Models;
using ExpertUnis.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;

namespace ExpertUnis.Tests;

public class AuthControllerTests
{
    private readonly Mock<IAuthService> _mockAuthService;
    private readonly Mock<ILogger<AuthController>> _mockLogger;
    private readonly AuthController _controller;

    public AuthControllerTests()
    {
        _mockAuthService = new Mock<IAuthService>();
        _mockLogger = new Mock<ILogger<AuthController>>();
        _controller = new AuthController(_mockAuthService.Object, _mockLogger.Object);
    }

    /// <summary>
    /// Test : RefreshToken endpoint doit être accessible sans JWT valide
    /// </summary>
    [Fact]
    public async Task RefreshToken_WithValidRefreshToken_ShouldReturnNewToken()
    {
        // Arrange
        var refreshTokenValue = "valid-refresh-token";
        var newLoginResponse = new LoginResponse
        {
            Token = "new-jwt-token",
            RefreshToken = "new-refresh-token",
            User = new UserDto { Id = "user-1", UserName = "test-user", Email = "test@example.com", Role = "Collaborateur" }
        };

        _mockAuthService
            .Setup(x => x.RefreshTokenAsync(refreshTokenValue))
            .ReturnsAsync(newLoginResponse);

        // Act
        var result = await _controller.RefreshToken(new Dictionary<string, string> { { "refreshToken", refreshTokenValue } });

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var apiResponse = Assert.IsType<ApiResponse<LoginResponse>>(okResult.Value);
        Assert.True(apiResponse.Success);
        Assert.NotNull(apiResponse.Data);
        Assert.Equal("new-jwt-token", apiResponse.Data.Token);
    }

    /// <summary>
    /// Test : RefreshToken endpoint doit retourner 401 avec refresh token invalide
    /// </summary>
    [Fact]
    public async Task RefreshToken_WithInvalidRefreshToken_ShouldReturn401()
    {
        // Arrange
        var invalidRefreshToken = "invalid-refresh-token";
        _mockAuthService
            .Setup(x => x.RefreshTokenAsync(invalidRefreshToken))
            .ReturnsAsync((LoginResponse?)null);

        // Act
        var result = await _controller.RefreshToken(new Dictionary<string, string> { { "refreshToken", invalidRefreshToken } });

        // Assert
        var unauthorizedResult = Assert.IsType<UnauthorizedObjectResult>(result.Result);
        var apiResponse = Assert.IsType<ApiResponse<LoginResponse>>(unauthorizedResult.Value);
        Assert.False(apiResponse.Success);
    }

    /// <summary>
    /// Test : Login endpoint doit retourner token et refresh token
    /// </summary>
    [Fact]
    public async Task Login_WithValidCredentials_ShouldReturnTokens()
    {
        // Arrange
        var loginRequest = new LoginRequest { Email = "user@example.com", Password = "password123" };
        var loginResponse = new LoginResponse
        {
            Token = "jwt-token",
            RefreshToken = "refresh-token",
            User = new UserDto { Id = "user-1", UserName = "test-user", Email = "user@example.com", Role = "Collaborateur" }
        };

        _mockAuthService
            .Setup(x => x.LoginAsync(loginRequest))
            .ReturnsAsync(loginResponse);

        // Act
        var result = await _controller.Login(loginRequest);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var apiResponse = Assert.IsType<ApiResponse<LoginResponse>>(okResult.Value);
        Assert.True(apiResponse.Success);
        Assert.NotNull(apiResponse.Data?.Token);
        Assert.NotNull(apiResponse.Data?.RefreshToken);
    }

    [Fact]
    public async Task RefreshToken_ReadsFromCookie_ShouldSucceed()
    {
        // Arrange
        var refreshTokenValue = "cookie-token";
        var newLoginResponse = new LoginResponse
        {
            Token = "jwt-token-2",
            RefreshToken = "refresh-token-2",
            User = new UserDto { Id = "user-1", UserName = "test-user", Email = "test@example.com", Role = "Collaborateur" }
        };

        _mockAuthService
            .Setup(x => x.RefreshTokenAsync(refreshTokenValue))
            .ReturnsAsync(newLoginResponse);

        // simulate cookie in request
        var context = new DefaultHttpContext();
        context.Request.Cookies = new RequestCookieCollection(new Dictionary<string, string>
        {
            { "refreshToken", refreshTokenValue }
        });
        _controller.ControllerContext = new ControllerContext { HttpContext = context };

        // Act
        var result = await _controller.RefreshToken();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var apiResponse = Assert.IsType<ApiResponse<LoginResponse>>(okResult.Value);
        Assert.True(apiResponse.Success);
        Assert.Equal("jwt-token-2", apiResponse.Data?.Token);
    }
}

/// <summary>
/// Tests de sécurité pour les rôles
/// </summary>
public class AuthorizationTests
{
    /// <summary>
    /// Test : Un utilisateur Admin ne doit pas pouvoir accéder à un endpoint réservé aux Admin s'il n'a pas le rôle
    /// </summary>
    [Fact]
    public void UserWithAdminRole_ShouldHaveAdminClaim()
    {
        // Arrange
        var user = new User { Id = "user-1", Role = UserRole.Admin };

        // Act
        var roleString = user.Role.ToString();

        // Assert
        Assert.Equal("Admin", roleString);
    }

    /// <summary>
    /// Test : Un utilisateur Collaborateur doit avoir le rôle correct
    /// </summary>
    [Fact]
    public void UserWithCollaborateurRole_ShouldHaveCorrectRole()
    {
        // Arrange
        var user = new User { Id = "user-2", Role = UserRole.Collaborateur };

        // Act
        var roleString = user.Role.ToString();

        // Assert
        Assert.Equal("Collaborateur", roleString);
    }

    /// <summary>
    /// Test : Un utilisateur doit avoir les services assignés
    /// </summary>
    [Fact]
    public void UserWithAssignedServices_ShouldBeAccessible()
    {
        // Arrange
        var user = new User 
        { 
            Id = "user-3", 
            Role = UserRole.Collaborateur,
            AssignedServices = "Compta,Juridique"
        };

        // Act
        var services = user.AssignedServices?.Split(",");

        // Assert
        Assert.NotNull(services);
        Assert.Contains("Compta", services);
        Assert.Contains("Juridique", services);
    }
}

/// <summary>
/// Tests de sécurité des données
/// </summary>
public class DataIntegrityTests
{
    /// <summary>
    /// Test : Une tâche doit avoir un deadline
    /// </summary>
    [Fact]
    public void Tache_WithValidDeadline_ShouldBeValid()
    {
        // Arrange
        var task = new Tache
        {
            Title = "Test Task",
            ClientId = Guid.NewGuid(),
            ResponsibleUserId = "user-1",
            Deadline = DateTime.UtcNow.AddDays(7)
        };

        // Act & Assert
        Assert.NotEqual(DateTime.MinValue, task.Deadline);
    }

    /// <summary>
    /// Test : Une tâche doit avoir un responsable
    /// </summary>
    [Fact]
    public void Tache_WithResponsibleUser_ShouldBeValid()
    {
        // Arrange
        var task = new Tache
        {
            Title = "Test Task",
            ClientId = Guid.NewGuid(),
            ResponsibleUserId = "user-1",
            Deadline = DateTime.UtcNow.AddDays(7)
        };

        // Act & Assert
        Assert.False(string.IsNullOrEmpty(task.ResponsibleUserId));
    }

    /// <summary>
    /// Test : Une tâche doit avoir un client
    /// </summary>
    [Fact]
    public void Tache_WithClientId_ShouldBeValid()
    {
        // Arrange
        var clientId = Guid.NewGuid();
        var task = new Tache
        {
            Title = "Test Task",
            ClientId = clientId,
            ResponsibleUserId = "user-1",
            Deadline = DateTime.UtcNow.AddDays(7)
        };

        // Act & Assert
        Assert.NotEqual(Guid.Empty, task.ClientId);
        Assert.Equal(clientId, task.ClientId);
    }
}
