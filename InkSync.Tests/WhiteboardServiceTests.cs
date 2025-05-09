using InkSync.Application.DTOs;
using InkSync.Application.Services;
using InkSync.Domain.Entities;
using InkSync.Domain.Repositories;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace InkSync.Tests.Services;

[TestClass]
public class WhiteboardServiceTests
{
    private Mock<IWhiteboardRepository> _repoMock;
    private WhiteboardService _service;

    [TestInitialize]
    public void Setup()
    {
        _repoMock = new Mock<IWhiteboardRepository>();
        _service = new WhiteboardService(_repoMock.Object);
    }

    [TestMethod]
    public async Task CreateWhiteboard_ShouldReturnDTO_WhenSuccessful()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var name = "Test Board";

        _repoMock
            .Setup(r => r.CreateWhiteboardAsync(It.IsAny<Whiteboard>(), userId))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _service.CreateWhiteboard(userId, name);

        // Assert
        Assert.AreEqual(name, result.Name);
        Assert.AreEqual(userId, result.UserID);
        Assert.AreNotEqual(Guid.Empty, result.WhiteboardID);
    }

    [TestMethod]
    public async Task GetWhiteboardsPerUser_ShouldReturnMappedDTOs()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var filter = "all";
        var whiteboards = new List<Whiteboard>
        {
            new Whiteboard("Board 1"),
            new Whiteboard("Board 2"),
        };

        _repoMock
            .Setup(r => r.GetWhiteboardsForUserAsync(userId, filter))
            .ReturnsAsync(whiteboards);

        // Act
        var result = await _service.GetWhiteboardsPerUser(userId, filter);

        // Assert
        Assert.AreEqual(2, result.Count);
        Assert.AreEqual("Board 1", result[0].Name);
    }

    [TestMethod]
    public async Task GetWhiteboardByID_ShouldReturnDTO_WhenExists()
    {
        // Arrange
        var whiteboardId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var whiteboard = new Whiteboard("Existing Board");

        _repoMock.Setup(r => r.GetWhiteboardByID(whiteboardId)).ReturnsAsync(whiteboard);

        // Act
        var result = await _service.GetWhiteboardByID(whiteboardId.ToString(), userId.ToString());

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual("Existing Board", result.Name);
        Assert.AreEqual(userId, result.UserID);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public async Task GetWhiteboardByID_ShouldThrow_WhenNotFound()
    {
        // Arrange
        var whiteboardId = Guid.NewGuid();
        var userId = Guid.NewGuid();

        _repoMock.Setup(r => r.GetWhiteboardByID(whiteboardId)).ReturnsAsync((Whiteboard)null);

        // Act
        await _service.GetWhiteboardByID(whiteboardId.ToString(), userId.ToString());
    }

    [TestMethod]
    public async Task UpdateWhiteboard_ShouldCallRepository()
    {
        // Arrange
        var dto = new WhiteboardDTO
        {
            WhiteboardID = Guid.NewGuid(),
            UserID = Guid.NewGuid(),
            Name = "Updated",
            IsTrashed = false,
        };

        _repoMock
            .Setup(r => r.UpdateWhiteboard(It.IsAny<Whiteboard>()))
            .Returns(Task.CompletedTask)
            .Verifiable();

        // Act
        await _service.UpdateWhiteboard(dto);

        // Assert
        _repoMock.Verify(r => r.UpdateWhiteboard(It.IsAny<Whiteboard>()), Times.Once);
    }

    [TestMethod]
    public async Task DeleteWhiteboard_ShouldCallRepository()
    {
        // Arrange
        var id = Guid.NewGuid();
        _repoMock.Setup(r => r.DeleteWhiteboardAsync(id)).Returns(Task.CompletedTask).Verifiable();

        // Act
        await _service.DeleteWhiteboard(id);

        // Assert
        _repoMock.Verify(r => r.DeleteWhiteboardAsync(id), Times.Once);
    }
}
