using InkSync.Application.Services;
using InkSync.Domain.Entities;
using InkSync.Domain.Repositories;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace InkSync.Tests.Services;

[TestClass]
public class WhiteBoardStateServiceTests
{
    private Mock<IWhiteBoardStateRepository> _repoMock;
    private WhiteBoardStateService _service;

    [TestInitialize]
    public void Setup()
    {
        _repoMock = new Mock<IWhiteBoardStateRepository>();
        _service = new WhiteBoardStateService(_repoMock.Object);
    }

    [TestMethod]
    public void GetState_ShouldReturnCorrectState()
    {
        // Arrange
        var boardId = Guid.NewGuid();
        var state = new WhiteBoardState(boardId, new List<Stroke>());
        _repoMock.Setup(r => r.GetState(boardId)).Returns(state);

        // Act
        var result = _service.GetState(boardId);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(boardId, result.ID);
        Assert.AreEqual(0, result.FreeHandDrawings.Count);
    }

    [TestMethod]
    public void AddStroke_ShouldAddStrokeAndSave()
    {
        // Arrange
        var boardId = Guid.NewGuid();
        var stroke = new Stroke(
            Guid.NewGuid(),
            new List<Domain.ValueObjects.Point>() { new Domain.ValueObjects.Point() },
            "black",
            12
        ); // You can add properties if Stroke has any
        var state = new WhiteBoardState(boardId, new List<Stroke>());

        _repoMock.Setup(r => r.GetState(boardId)).Returns(state);
        _repoMock.Setup(r => r.SaveState(boardId, It.IsAny<WhiteBoardState>())).Verifiable();

        // Act
        _service.AddStroke(boardId, stroke);

        // Assert
        Assert.AreEqual(1, state.FreeHandDrawings.Count);
        Assert.AreSame(stroke, state.FreeHandDrawings[0]);
        _repoMock.Verify(r => r.SaveState(boardId, state), Times.Once);
    }
}
