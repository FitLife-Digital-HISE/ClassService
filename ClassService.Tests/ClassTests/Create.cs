using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Models;
using Clients;
using ClassService.Controllers;
using ClassService.Repositories;
using Moq;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace ClassServiceTests;

[TestClass]
public class CreateClass
{
    private Mock<IClassRepository> _mockRepository;
    private Mock<IUserServiceClient> _mockUserServiceClient;
    private Mock<ILogger<ClassController>> _mockLogger;
    private ClassController _controller;

    private Class classItem = new Class(
        1,
        "Yoga",
        "Yoga for beginners",
        20,
        5,
        new DateTime(2026, 12, 10, 10, 0, 0),
        new DateTime(2026, 12, 10, 11, 0, 0),
        "Fitness",
        "Aarhus",
        "Studio 1",
        2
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
            new Mock<IClassBookingRepository>().Object,
            _mockUserServiceClient.Object
        );
        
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
    }
    

    [TestMethod]
    public async Task Create_ReturnsOk()
    {
        _mockUserServiceClient.Setup(u => u.GetUserAsync(classItem.CoachId))
            .ReturnsAsync(coach);

        _mockRepository.Setup(r => r.Create(classItem))
            .ReturnsAsync(classItem);

        var result = await _controller.Create(classItem);

        Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));

        _mockUserServiceClient.Verify(
            u => u.GetUserAsync(classItem.CoachId), Times.Once);

        _mockRepository.Verify(r => r.Create(classItem), Times.Once);
    }

    [TestMethod]
    public async Task Create_ReturnsNotFound_WhenCoachDoesNotExist()
    {
        _mockUserServiceClient.Setup(u => u.GetUserAsync(classItem.CoachId))
            .ReturnsAsync((User?)null);

        var result = await _controller.Create(classItem);

        Assert.IsInstanceOfType(result.Result, typeof(NotFoundObjectResult));

        _mockRepository.Verify(r => r.Create(classItem), Times.Never);
    }

    [TestMethod]
    public async Task Create_ReturnsBadRequest_WhenUserIsNotCoach()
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

        var result = await _controller.Create(classItem);

        Assert.IsInstanceOfType(result.Result, typeof(BadRequestObjectResult));

        _mockRepository.Verify(r => r.Create(classItem), Times.Never);
    }

    [TestMethod]
    public async Task Create_ReturnsInternalServerError_WhenRepositoryFails()
    {
        _mockUserServiceClient.Setup(u => u.GetUserAsync(classItem.CoachId))
            .ReturnsAsync(coach);

        _mockRepository.Setup(r => r.Create(classItem))
            .ThrowsAsync(new Exception());

        var result = await _controller.Create(classItem);

        Assert.IsInstanceOfType(result.Result, typeof(StatusCodeResult));

        Assert.AreEqual(
            500,
            ((StatusCodeResult)result.Result!).StatusCode
        );
    }

    [TestMethod]
    public async Task Create_ReturnsInternalServerError_WhenUserServiceFails()
    {
        _mockUserServiceClient.Setup(u => u.GetUserAsync(classItem.CoachId))
            .ThrowsAsync(new Exception());

        var result = await _controller.Create(classItem);

        Assert.IsInstanceOfType(result.Result, typeof(StatusCodeResult));

        Assert.AreEqual(
            500,
            ((StatusCodeResult)result.Result!).StatusCode
        );

        _mockRepository.Verify(r => r.Create(classItem), Times.Never);
    }
    
    [TestMethod]
    public async Task Create_UsesAuthenticatedCoachId_AndResetsParticipants()
    {
        classItem.CoachId = 99;
        classItem.Participants = 10;

        _mockUserServiceClient.Setup(u => u.GetUserAsync(2))
            .ReturnsAsync(coach);

        _mockRepository.Setup(r => r.Create(classItem))
            .ReturnsAsync(classItem);

        var result = await _controller.Create(classItem);

        Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));
        Assert.AreEqual(2, classItem.CoachId);
        Assert.AreEqual(0, classItem.Participants);

        _mockRepository.Verify(r => r.Create(classItem), Times.Once);
    }
    
    [TestMethod]
    public async Task Create_ReturnsForbidden_WhenUserIdClaimIsMissing()
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.Role, "Coach")
        };

        var identity = new ClaimsIdentity(claims, "TestAuth");

        _controller.ControllerContext.HttpContext.User =
            new ClaimsPrincipal(identity);

        var result = await _controller.Create(classItem);

        Assert.IsInstanceOfType(result.Result, typeof(ForbidResult));

        _mockRepository.Verify(
            r => r.Create(It.IsAny<Class>()),
            Times.Never);
    }
}
