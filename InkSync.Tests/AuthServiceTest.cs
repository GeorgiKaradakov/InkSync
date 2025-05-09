using System.Net;
using InkSync.Application.Abstraction;
using InkSync.Application.DTOs;
using InkSync.Application.Services;
using InkSync.Application.Utils;
using InkSync.Domain.Entities;
using InkSync.Domain.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace InkSync.Tests.Services;

[TestClass]
public class AuthServiceTests
{
    private Mock<IUserRepository> _userRepoMock;
    private Mock<ITokenService> _tokenServiceMock;
    private Mock<IHttpContextAccessor> _httpContextAccessorMock;
    private AuthService _authService;

    [TestInitialize]
    public void Setup()
    {
        _userRepoMock = new Mock<IUserRepository>();
        _tokenServiceMock = new Mock<ITokenService>();
        _httpContextAccessorMock = new Mock<IHttpContextAccessor>();

        var httpContext = new DefaultHttpContext();
        httpContext.Connection.RemoteIpAddress = IPAddress.Parse("127.0.0.1");
        _httpContextAccessorMock.Setup(x => x.HttpContext).Returns(httpContext);

        _authService = new AuthService(
            _userRepoMock.Object,
            _tokenServiceMock.Object,
            _httpContextAccessorMock.Object
        );
    }

    [TestMethod]
    public async Task LoginUser_ShouldReturnAuthResponse_WhenValidCredentials()
    {
        // Arrange
        var password = "SecurePass123!";
        var userDto = new LoginUserDTO { Email = "user@example.com", Password = password };
        var user = new User(
            Guid.NewGuid(),
            "Test",
            "User",
            "UserName",
            userDto.Email,
            PasswordHasher.Hash(password)
        );

        _userRepoMock.Setup(r => r.GetUserByEmailAsync(userDto.Email)).ReturnsAsync(user);
        _tokenServiceMock
            .Setup(t => t.GenerateRefreshToken())
            .Returns(
                new RefreshTokenDTO
                {
                    RefreshToken = "refresh123",
                    ExpiresAt = DateTime.UtcNow.AddDays(1),
                }
            );
        _tokenServiceMock.Setup(t => t.GenerateJwtToken(user)).Returns("access-token");

        // Act
        var result = await _authService.LoginUser(userDto);

        // Assert
        Assert.AreEqual("access-token", result.AccessToken);
        Assert.AreEqual("refresh123", result.RefreshToken);
        Assert.AreEqual(user.ID, result.UserId);
        Assert.AreEqual(user.Email, result.Email);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public async Task LoginUser_ShouldThrow_WhenWrongPassword()
    {
        var userDto = new LoginUserDTO { Email = "user@example.com", Password = "wrongpass" };
        var user = new User(
            Guid.NewGuid(),
            "Test",
            "User",
            "UserName",
            userDto.Email,
            PasswordHasher.Hash("correctpass")
        );

        _userRepoMock.Setup(r => r.GetUserByEmailAsync(userDto.Email)).ReturnsAsync(user);

        await _authService.LoginUser(userDto);
    }

    [TestMethod]
    public async Task RegisterUser_ShouldReturnAuthResponse_WhenValid()
    {
        var userDto = new RegisterUserDTO
        {
            FirstName = "Jane",
            LastName = "Doe",
            Email = "jane@example.com",
            Password = "StrongPass1!",
            RepeatPassword = "StrongPass1!",
            AgreeTermsAndConditions = true,
        };

        var user = new User(
            Guid.NewGuid(),
            userDto.FirstName,
            userDto.LastName,
            "UserName",
            userDto.Email,
            PasswordHasher.Hash("correctpass")
        );

        _userRepoMock.Setup(r => r.CreateUserAsync(It.IsAny<User>())).ReturnsAsync(user);
        _tokenServiceMock
            .Setup(t => t.GenerateRefreshToken())
            .Returns(
                new RefreshTokenDTO
                {
                    RefreshToken = "refreshXYZ",
                    ExpiresAt = DateTime.UtcNow.AddDays(2),
                }
            );
        _tokenServiceMock.Setup(t => t.GenerateJwtToken(user)).Returns("access-token");

        var result = await _authService.RegisterUser(userDto);

        Assert.AreEqual("access-token", result.AccessToken);
        Assert.AreEqual("refreshXYZ", result.RefreshToken);
        Assert.AreEqual(user.ID, result.UserId);
        Assert.AreEqual(userDto.Email, result.Email);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public async Task RegisterUser_ShouldThrow_WhenUserCreationFails()
    {
        var userDto = new RegisterUserDTO
        {
            FirstName = "Fail",
            LastName = "Case",
            Email = "fail@example.com",
            Password = "StrongPass1!",
            RepeatPassword = "StrongPass1!",
            AgreeTermsAndConditions = true,
        };

        _userRepoMock.Setup(r => r.CreateUserAsync(It.IsAny<User>())).ReturnsAsync((User)null);

        await _authService.RegisterUser(userDto);
    }
}
