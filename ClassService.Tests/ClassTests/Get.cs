
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Models;
using ClassService.Controllers;
using ClassService.Repositories;
using Clients;
using Moq;

namespace ClassServiceTests;

[TestClass]
public class GetClass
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
            new Mock<IClassBookingRepository>().Object,
            _mockUserServiceClient.Object);
    }

    [TestMethod]
    public async Task GetById_ReturnsOk()
    {
        _mockRepository.Setup(r => r.GetById(1))
            .ReturnsAsync(classItem);

        var result = await _controller.GetById(1);

        Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));
        _mockRepository.Verify(r => r.GetById(1), Times.Once);
    }

    [TestMethod]
    public async Task GetById_ReturnsNotFound()
    {
        _mockRepository.Setup(r => r.GetById(1))
            .ReturnsAsync((Class?)null);

        var result = await _controller.GetById(1);

        Assert.IsInstanceOfType(result.Result, typeof(NotFoundResult));
    }

    [TestMethod]
    public async Task GetById_ReturnsBadRequest()
    {
        _mockRepository.Setup(r => r.GetById(1))
            .ThrowsAsync(new Exception());

        var result = await _controller.GetById(1);

        Assert.IsInstanceOfType(result.Result, typeof(BadRequestResult));
    }

    [TestMethod]
    public async Task GetAll_ReturnsOk()
    {
        var classes = new List<Class> { classItem };

        _mockRepository.Setup(r => r.GetAll())
            .ReturnsAsync(classes);

        var result = await _controller.GetAll();

        Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));
        _mockRepository.Verify(r => r.GetAll(), Times.Once);
    }

    [TestMethod]
    public async Task GetAll_ReturnsEmptyList()
    {
        _mockRepository.Setup(r => r.GetAll())
            .ReturnsAsync(new List<Class>());

        var result = await _controller.GetAll();

        Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));

        var okResult = (OkObjectResult)result.Result!;
        Assert.AreEqual(0, ((List<Class>)okResult.Value!).Count);
    }

    [TestMethod]
    public async Task GetAll_ReturnsBadRequest()
    {
        _mockRepository.Setup(r => r.GetAll())
            .ThrowsAsync(new Exception());

        var result = await _controller.GetAll();

        Assert.IsInstanceOfType(result.Result, typeof(BadRequestResult));
    }
}
