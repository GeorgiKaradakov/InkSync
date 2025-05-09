using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using InkSync.Application.DTOs;
using InkSync.Application.Services;
using InkSync.Domain.Entities;
using InkSync.Domain.Repositories;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace InkSync.Tests.Services;

[TestClass]
public class TokenServiceTests
{
    private TokenService _tokenService;
    private Mock<IUserRepository> _userRepoMock;
    private Mock<ITokenRepository> _tokenRepoMock;

    [TestInitialize]
    public void Setup()
    {
        // Set environment variables
        Environment.SetEnvironmentVariable("Issuer", "TestIssuer");
        Environment.SetEnvironmentVariable("Audience", "TestAudience");
        Environment.SetEnvironmentVariable(
            "SecretKey",
            "1234567890123456789012345678901234567890123456789012345678901234"
        ); // 20+ chars
        Environment.SetEnvironmentVariable("LifeTime", "60");

        _userRepoMock = new Mock<IUserRepository>();
        _tokenRepoMock = new Mock<ITokenRepository>();

        _tokenService = new TokenService(_userRepoMock.Object, _tokenRepoMock.Object);
    }

    [TestMethod]
    public void GenerateJwtToken_ShouldReturnValidToken()
    {
        // Arrange
        var user = new User(
            Guid.NewGuid(),
            "Test",
            "User",
            "TestUser",
            "test@example.com",
            "passHash"
        );

        // Act
        var token = _tokenService.GenerateJwtToken(user);

        // Assert
        Assert.IsFalse(string.IsNullOrEmpty(token));
        var handler = new JwtSecurityTokenHandler();
        var readToken = handler.ReadJwtToken(token);
        Assert.AreEqual("TestIssuer", readToken.Issuer);
        Assert.AreEqual("TestAudience", readToken.Audiences.First());
    }

    [TestMethod]
    public void GenerateRefreshToken_ShouldReturn64ByteBase64String()
    {
        // Act
        var refresh = _tokenService.GenerateRefreshToken();

        // Assert
        Assert.IsFalse(string.IsNullOrEmpty(refresh.RefreshToken));
        Assert.IsTrue(refresh.ExpiresAt > DateTime.UtcNow);
        var bytes = Convert.FromBase64String(refresh.RefreshToken);
        Assert.AreEqual(64, bytes.Length);
    }

    [TestMethod]
    public void ValidateJwt_ShouldReturnClaimsPrincipal_WhenTokenIsValid()
    {
        // Arrange
        var user = new User(
            Guid.NewGuid(),
            "Test",
            "User",
            "ValidUser",
            "valid@example.com",
            "passHash"
        );

        var token = _tokenService.GenerateJwtToken(user);

        // Act
        var principal = _tokenService.ValidateJwt(token);

        // Assert
        Assert.IsNotNull(principal);
        Assert.AreEqual(user.Email, principal.FindFirst(ClaimTypes.Email)?.Value);
        Assert.AreEqual(user.UserName, principal.FindFirst(ClaimTypes.Name)?.Value);
    }

    [TestMethod]
    public async Task SaveRefreshToken_ShouldCallRepo()
    {
        // Arrange
        var dto = new UserTokensDTO
        {
            Id = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            Token = "refresh123",
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            IsRevoked = false,
            IpAddress = "127.0.0.1",
        };

        _tokenRepoMock
            .Setup(r => r.SaveRefreshTokenAsync(It.IsAny<UserTokens>()))
            .ReturnsAsync("OK")
            .Verifiable();

        // Act
        await _tokenService.SaveRefreshToken(dto);

        // Assert
        _tokenRepoMock.Verify(r => r.SaveRefreshTokenAsync(It.IsAny<UserTokens>()), Times.Once);
    }
}
