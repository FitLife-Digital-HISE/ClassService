using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Models;
using ClassService.Controllers;
using ClassService.Repositories;
using Clients;
using Moq;

namespace ClassServiceTests;

[TestClass]
public class DeleteClass
{
    private Mock<IClassRepository> _mockRepository;
    private Mock<ILogger<ClassController>> _mockLogger;
    private ClassController _controller;
    private Mock<IUserServiceClient> _mockUserServiceClient;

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
        _mockUserServiceClient = new Mock<IUserServiceClient>();

        _controller = new ClassController(
            _mockLogger.Object,
            _mockRepository.Object,
            _mockUserServiceClient.Object);
    }

    [TestMethod]
    public async Task Delete_ReturnsNoContent()
    {
        _mockRepository.Setup(r => r.Delete(1))
            .ReturnsAsync(classItem);

        var result = await _controller.Delete(1);

        Assert.IsInstanceOfType(result, typeof(NoContentResult));
        _mockRepository.Verify(r => r.Delete(1), Times.Once);
    }

    [TestMethod]
    public async Task Delete_ReturnsNotFound()
    {
        _mockRepository.Setup(r => r.Delete(1))
            .ReturnsAsync((Class?)null);

        var result = await _controller.Delete(1);

        Assert.IsInstanceOfType(result, typeof(NotFoundResult));
    }

    [TestMethod]
    public async Task Delete_ReturnsBadRequest()
    {
        _mockRepository.Setup(r => r.Delete(1))
            .ThrowsAsync(new Exception());

        var result = await _controller.Delete(1);

        Assert.IsInstanceOfType(result, typeof(BadRequestResult));
    }
}