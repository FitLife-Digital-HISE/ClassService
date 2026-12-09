
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Models;
using ClassService.Controllers;
using ClassService.Repositories;
using Moq;

namespace ClassServiceTests;

[TestClass]
public class UpdateClass
{
    private Mock<IClassRepository> _mockRepository;
    private Mock<ILogger<ClassController>> _mockLogger;
    private ClassController _controller;

    private Class classItem = new Class(
        1, "Yoga", "Yoga for beginners", 20, 5,
        new DateTime(2026, 12, 10, 10, 0, 0),
        new DateTime(2026, 12, 10, 11, 0, 0),
        "Fitness", "Aarhus", "Studio 1", 2
    );

    [TestInitialize]
    public void Setup()
    {
        _mockRepository = new Mock<IClassRepository>();
        _mockLogger = new Mock<ILogger<ClassController>>();
        _controller = new ClassController(_mockLogger.Object, _mockRepository.Object);
    }

    [TestMethod]
    public async Task Update_ReturnsNoContent()
    {
        _mockRepository.Setup(r => r.Update(1, classItem))
            .ReturnsAsync(classItem);

        var result = await _controller.Update(1, classItem);

        Assert.IsInstanceOfType(result, typeof(NoContentResult));
        _mockRepository.Verify(r => r.Update(1, classItem), Times.Once);
    }

    [TestMethod]
    public async Task Update_ReturnsNotFound()
    {
        _mockRepository.Setup(r => r.Update(1, classItem))
            .ReturnsAsync((Class?)null);

        var result = await _controller.Update(1, classItem);

        Assert.IsInstanceOfType(result, typeof(NotFoundResult));
    }

    [TestMethod]
    public async Task Update_UsesIdFromRoute()
    {
        _mockRepository.Setup(r => r.Update(2, classItem))
            .ReturnsAsync(classItem);

        var result = await _controller.Update(2, classItem);

        Assert.IsInstanceOfType(result, typeof(NoContentResult));

        _mockRepository.Verify(
            r => r.Update(2, classItem),
            Times.Once);
    }

    [TestMethod]
    public async Task Update_ReturnsBadRequest()
    {
        _mockRepository.Setup(r => r.Update(1, classItem))
            .ThrowsAsync(new Exception());

        var result = await _controller.Update(1, classItem);

        Assert.IsInstanceOfType(result, typeof(BadRequestResult));
    }
}
