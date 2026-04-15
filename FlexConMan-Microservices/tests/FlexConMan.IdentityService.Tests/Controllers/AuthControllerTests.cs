using FlexConMan.IdentityService.Controllers;
using FlexConMan.IdentityService.Models;
using FlexConMan.IdentityService.Services;
using FlexConMan.Shared.Contracts.DTOs;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace FlexConMan.IdentityService.Tests.Controllers;

public class AuthControllerTests
{
    private readonly Mock<UserManager<User>> _userManagerMock;
    private readonly Mock<SignInManager<User>> _signInManagerMock;
    private readonly Mock<IJwtTokenService> _jwtTokenServiceMock;
    private readonly Mock<ILogger<AuthController>> _loggerMock;
    private readonly AuthController _controller;

    public AuthControllerTests()
    {
        var userStoreMock = new Mock<IUserStore<User>>();
        _userManagerMock = new Mock<UserManager<User>>(
            userStoreMock.Object, null!, null!, null!, null!, null!, null!, null!, null!);

        var contextAccessorMock = new Mock<IHttpContextAccessor>();
        var userClaimsPrincipalFactoryMock = new Mock<IUserClaimsPrincipalFactory<User>>();
        _signInManagerMock = new Mock<SignInManager<User>>(
            _userManagerMock.Object,
            contextAccessorMock.Object,
            userClaimsPrincipalFactoryMock.Object,
            null!, null!, null!, null!);

        _jwtTokenServiceMock = new Mock<IJwtTokenService>();
        _loggerMock = new Mock<ILogger<AuthController>>();

        _controller = new AuthController(
            _userManagerMock.Object,
            _signInManagerMock.Object,
            _jwtTokenServiceMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task Login_WithValidCredentials_ReturnsOkWithTokens()
    {
        // Arrange
        var user = new User
        {
            Id = "user-123",
            Email = "test@example.com",
            UserName = "test@example.com",
            Name = "Test",
            Firstname = "User"
        };
        var roles = new List<string> { "USER" };
        var request = new LoginRequest("test@example.com", "Password123!");
        var expiresAt = DateTime.UtcNow.AddHours(1);

        _userManagerMock.Setup(x => x.FindByEmailAsync(request.Email))
            .ReturnsAsync(user);
        _signInManagerMock.Setup(x => x.CheckPasswordSignInAsync(user, request.Password, false))
            .ReturnsAsync(Microsoft.AspNetCore.Identity.SignInResult.Success);
        _userManagerMock.Setup(x => x.GetRolesAsync(user))
            .ReturnsAsync(roles);
        _jwtTokenServiceMock.Setup(x => x.GenerateTokensAsync(user, roles))
            .ReturnsAsync(("access-token", "refresh-token", expiresAt));

        // Act
        var result = await _controller.Login(request);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeOfType<LoginResponse>().Subject;
        response.AccessToken.Should().Be("access-token");
        response.RefreshToken.Should().Be("refresh-token");
        response.User.Email.Should().Be("test@example.com");
    }

    [Fact]
    public async Task Login_WithInvalidEmail_ReturnsUnauthorized()
    {
        // Arrange
        var request = new LoginRequest("nonexistent@example.com", "Password123!");

        _userManagerMock.Setup(x => x.FindByEmailAsync(request.Email))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _controller.Login(request);

        // Assert
        result.Result.Should().BeOfType<UnauthorizedObjectResult>();
    }

    [Fact]
    public async Task Login_WithInvalidPassword_ReturnsUnauthorized()
    {
        // Arrange
        var user = new User { Id = "user-123", Email = "test@example.com" };
        var request = new LoginRequest("test@example.com", "WrongPassword!");

        _userManagerMock.Setup(x => x.FindByEmailAsync(request.Email))
            .ReturnsAsync(user);
        _signInManagerMock.Setup(x => x.CheckPasswordSignInAsync(user, request.Password, false))
            .ReturnsAsync(Microsoft.AspNetCore.Identity.SignInResult.Failed);

        // Act
        var result = await _controller.Login(request);

        // Assert
        result.Result.Should().BeOfType<UnauthorizedObjectResult>();
    }

    [Fact]
    public async Task Register_WithValidData_ReturnsCreatedWithTokens()
    {
        // Arrange
        var request = new RegisterRequest(
            "newuser@example.com",
            "Password123!",
            "Password123!",
            "New",
            "User");
        var roles = new List<string> { "USER" };
        var expiresAt = DateTime.UtcNow.AddHours(1);

        _userManagerMock.Setup(x => x.FindByEmailAsync(request.Email))
            .ReturnsAsync((User?)null);
        _userManagerMock.Setup(x => x.CreateAsync(It.IsAny<User>(), request.Password))
            .ReturnsAsync(IdentityResult.Success);
        _userManagerMock.Setup(x => x.AddToRoleAsync(It.IsAny<User>(), "USER"))
            .ReturnsAsync(IdentityResult.Success);
        _userManagerMock.Setup(x => x.GetRolesAsync(It.IsAny<User>()))
            .ReturnsAsync(roles);
        _jwtTokenServiceMock.Setup(x => x.GenerateTokensAsync(It.IsAny<User>(), roles))
            .ReturnsAsync(("access-token", "refresh-token", expiresAt));

        // Act
        var result = await _controller.Register(request);

        // Assert
        var createdResult = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
        var response = createdResult.Value.Should().BeOfType<LoginResponse>().Subject;
        response.AccessToken.Should().Be("access-token");
        response.User.Firstname.Should().Be("User");
    }

    [Fact]
    public async Task Register_WithMismatchedPasswords_ReturnsBadRequest()
    {
        // Arrange
        var request = new RegisterRequest(
            "newuser@example.com",
            "Password123!",
            "DifferentPassword!",
            "New",
            "User");

        // Act
        var result = await _controller.Register(request);

        // Assert
        result.Result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task Register_WithExistingEmail_ReturnsBadRequest()
    {
        // Arrange
        var existingUser = new User { Id = "existing-123", Email = "existing@example.com" };
        var request = new RegisterRequest(
            "existing@example.com",
            "Password123!",
            "Password123!",
            "Existing",
            "User");

        _userManagerMock.Setup(x => x.FindByEmailAsync(request.Email))
            .ReturnsAsync(existingUser);

        // Act
        var result = await _controller.Register(request);

        // Assert
        result.Result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task Refresh_WithValidToken_ReturnsNewTokens()
    {
        // Arrange
        var request = new RefreshTokenRequest("valid-refresh-token");
        var expiresAt = DateTime.UtcNow.AddHours(1);

        _jwtTokenServiceMock.Setup(x => x.RefreshTokenAsync(request.RefreshToken))
            .ReturnsAsync(("new-access-token", "new-refresh-token", expiresAt));

        // Act
        var result = await _controller.Refresh(request);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task Refresh_WithInvalidToken_ReturnsUnauthorized()
    {
        // Arrange
        var request = new RefreshTokenRequest("invalid-refresh-token");

        _jwtTokenServiceMock.Setup(x => x.RefreshTokenAsync(request.RefreshToken))
            .ReturnsAsync((ValueTuple<string, string, DateTime>?)null);

        // Act
        var result = await _controller.Refresh(request);

        // Assert
        result.Result.Should().BeOfType<UnauthorizedObjectResult>();
    }
}
