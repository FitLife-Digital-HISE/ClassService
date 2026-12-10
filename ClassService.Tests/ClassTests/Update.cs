
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Models;
using Clients;
using ClassService.Controllers;
using ClassService.Repositories;
using Moq;

namespace ClassServiceTests;

[TestClass]
public class UpdateClass
{
    private Mock<IClassRepository> _mockRepository;
    private Mock<IUserServiceClient> _mockUserServiceClient;
    private Mock<ILogger<ClassController>> _mockLogger;
    private ClassController _controller;

    private Class classItem = new Class(
        1, "Yoga", "Yoga for beginners", 20, 5,
        new DateTime(2026, 12, 10, 10, 0, 0),
        new DateTime(2026, 12, 10, 11, 0, 0),
        "Fitness", "Aarhus", "Studio 1", 2
    );

    private User coach = new User(
        2,
        "Peter Jensen",
        "peter@test.dk",
        "12345678",
        "hashedpassword",
        Roles.Coach
    );

    [TestInitialize]
    public void Setup()
    {
        _mockRepository = new Mock<IClassRepository>();
        _mockUserServiceClient = new Mock<IUserServiceClient>();
        _mockLogger = new Mock<ILogger<ClassController>>();

        _controller = new ClassController(
            _mockLogger.Object,
            _mockRepository.Object,
            _mockUserServiceClient.Object
        );
    }

    [TestMethod]
    public async Task Update_ReturnsOk()
    {
        _mockUserServiceClient.Setup(u => u.GetUserAsync(classItem.CoachId))
            .ReturnsAsync(coach);

        _mockRepository.Setup(r => r.Update(1, classItem))
            .ReturnsAsync(classItem);

        var result = await _controller.Update(1, classItem);

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));

        _mockUserServiceClient.Verify(
            u => u.GetUserAsync(classItem.CoachId), Times.Once);

        _mockRepository.Verify(r => r.Update(1, classItem), Times.Once);
    }

    [TestMethod]
    public async Task Update_ReturnsNotFound_WhenCoachDoesNotExist()
    {
        _mockUserServiceClient.Setup(u => u.GetUserAsync(classItem.CoachId))
            .ReturnsAsync((User?)null);

        var result = await _controller.Update(1, classItem);

        Assert.IsInstanceOfType(result, typeof(NotFoundObjectResult));

        _mockRepository.Verify(r => r.Update(1, classItem), Times.Never);
    }

    [TestMethod]
    public async Task Update_ReturnsBadRequest_WhenUserIsNotCoach()
    {
        var member = new User(
            2,
            "Maria Sørensen",
            "maria@test.dk",
            "12345678",
            "hashedpassword",
            Roles.Member
        );

        _mockUserServiceClient.Setup(u => u.GetUserAsync(classItem.CoachId))
            .ReturnsAsync(member);

        var result = await _controller.Update(1, classItem);

        Assert.IsInstanceOfType(result, typeof(BadRequestObjectResult));

        _mockRepository.Verify(r => r.Update(1, classItem), Times.Never);
    }

    [TestMethod]
    public async Task Update_ReturnsNotFound_WhenClassDoesNotExist()
    {
        _mockUserServiceClient.Setup(u => u.GetUserAsync(classItem.CoachId))
            .ReturnsAsync(coach);

        _mockRepository.Setup(r => r.Update(1, classItem))
            .ReturnsAsync((Class?)null);

        var result = await _controller.Update(1, classItem);

        Assert.IsInstanceOfType(result, typeof(NotFoundResult));
    }

    [TestMethod]
    public async Task Update_ReturnsInternalServerError_WhenRepositoryFails()
    {
        _mockUserServiceClient.Setup(u => u.GetUserAsync(classItem.CoachId))
            .ReturnsAsync(coach);

        _mockRepository.Setup(r => r.Update(1, classItem))
            .ThrowsAsync(new Exception());

        var result = await _controller.Update(1, classItem);

        Assert.IsInstanceOfType(result, typeof(StatusCodeResult));

        Assert.AreEqual(
            500,
            ((StatusCodeResult)result).StatusCode
        );
    }

    [TestMethod]
    public async Task Update_ReturnsInternalServerError_WhenUserServiceFails()
    {
        _mockUserServiceClient.Setup(u => u.GetUserAsync(classItem.CoachId))
            .ThrowsAsync(new Exception());

        var result = await _controller.Update(1, classItem);

        Assert.IsInstanceOfType(result, typeof(StatusCodeResult));

        Assert.AreEqual(
            500,
            ((StatusCodeResult)result).StatusCode
        );

        _mockRepository.Verify(
            r => r.Update(It.IsAny<int>(), It.IsAny<Class>()),
            Times.Never);
    }
}
