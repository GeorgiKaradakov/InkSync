using InkSync.Application.DTOs;
using InkSync.Application.Services;
using InkSync.Domain.Entities;
using InkSync.Domain.Repositories;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace InkSync.Tests.Services;

[TestClass]
public class UserServiceTests
{
    private Mock<IUserRepository> _userRepoMock;
    private UserService _userService;

    [TestInitialize]
    public void Setup()
    {
        _userRepoMock = new Mock<IUserRepository>();
        _userService = new UserService(_userRepoMock.Object);
    }

    [TestMethod]
    public async Task GetUserByEmailAsync_ShouldReturnUserDTO_WhenUserExists()
    {
        // Arrange
        var email = "user@example.com";
        var user = new User(
            Guid.NewGuid(),
            "John",
            "Doe",
            "johnny",
            email,
            new DateTime(2000, 1, 1),
            "A test user",
            "image.png",
            "User"
        );

        _userRepoMock.Setup(r => r.GetUserByEmailAsync(email)).ReturnsAsync(user);

        // Act
        var result = await _userService.GetUserByEmailAsync(email);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(user.ID, result.ID);
        Assert.AreEqual(user.Email, result.Email);
        Assert.AreEqual(user.UserName, result.UserName);
        Assert.AreEqual(user.Role, result.Role);
    }

    [TestMethod]
    public async Task GetUserByEmailAsync_ShouldReturnNull_WhenUserDoesNotExist()
    {
        // Arrange
        var email = "nonexistent@example.com";
        _userRepoMock.Setup(r => r.GetUserByEmailAsync(email)).ReturnsAsync((User)null);

        // Act
        var result = await _userService.GetUserByEmailAsync(email);

        // Assert
        Assert.IsNull(result);
    }

    [TestMethod]
    public async Task GetUserByIdAsync_ShouldReturnUserDTO_WhenUserExists()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new User(
            userId,
            "Jane",
            "Smith",
            "jsmith",
            "jane@example.com",
            new DateTime(1995, 5, 5),
            "Test description",
            "profile.jpg",
            "Admin"
        );

        _userRepoMock.Setup(r => r.GetUserByIdAsync(userId)).ReturnsAsync(user);

        // Act
        var result = await _userService.GetUserByIdAsync(userId);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(userId, result.ID);
        Assert.AreEqual(user.Email, result.Email);
        Assert.AreEqual(user.UserName, result.UserName);
        Assert.AreEqual(user.Role, result.Role);
    }

    [TestMethod]
    public async Task GetUserByIdAsync_ShouldReturnNull_WhenUserDoesNotExist()
    {
        // Arrange
        var userId = Guid.NewGuid();
        _userRepoMock.Setup(r => r.GetUserByIdAsync(userId)).ReturnsAsync((User)null);

        // Act
        var result = await _userService.GetUserByIdAsync(userId);

        // Assert
        Assert.IsNull(result);
    }
}
