using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Models;
using ClassService.Controllers;
using ClassService.Repositories;
using Clients;
using Moq;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;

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
            new Mock<IClassBookingRepository>().Object,
            _mockUserServiceClient.Object);
        
        var claims = new[]
        {
            new Claim("UserId", "2"),
            new Claim(ClaimTypes.Role, "Coach")
        };

        var identity = new ClaimsIdentity(claims, "TestAuth");

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(identity)
            }
        };

        _mockRepository.Setup(r => r.GetById(1))
            .ReturnsAsync(classItem);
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
        _mockRepository.Setup(r => r.GetById(1))
            .ReturnsAsync((Class?)null);

        var result = await _controller.Delete(1);

        Assert.IsInstanceOfType(result, typeof(NotFoundResult));

        _mockRepository.Verify(r => r.Delete(1), Times.Never);
    }

    [TestMethod]
    public async Task Delete_ReturnsBadRequest()
    {
        _mockRepository.Setup(r => r.Delete(1))
            .ThrowsAsync(new Exception());

        var result = await _controller.Delete(1);

        Assert.IsInstanceOfType(result, typeof(BadRequestResult));
    }
    
    [TestMethod]
    public async Task Delete_ReturnsForbidden_WhenCoachIsNotOwner()
    {
        classItem.CoachId = 3;

        var result = await _controller.Delete(1);

        Assert.IsInstanceOfType(result, typeof(ForbidResult));

        _mockRepository.Verify(
            r => r.Delete(1),
            Times.Never);
    }
}