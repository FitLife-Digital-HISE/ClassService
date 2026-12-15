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
public class CreateClassBooking
{
    private Mock<IClassBookingRepository> _mockRepository;
    private Mock<IClassRepository> _mockClassRepository;
    private Mock<IUserServiceClient> _mockUserServiceClient;
    private Mock<ILogger<ClassBookingController>> _mockLogger;
    private ClassBookingController _controller;

    private ClassBooking classBooking = new ClassBooking(
        1,
        ClassBooking.BookingStatus.Booked,
        1,
        2
        );

    private User member = new User(
        2,
        "Maria Sørensen",
        "maria@test.dk",
        "12345678",
        "hashedpassword",
        Roles.Member
    );
    private Class classItem = new Class(
        1,
        "Strength Training",
        "Upper body workout",
        20,
        5,
        DateTime.UtcNow.AddDays(1),
        DateTime.UtcNow.AddDays(1).AddHours(1),
        "Strength",
        "Aarhus",
        "Studio 1",
        3
    );

    [TestInitialize]
    public void Setup()
    {
        _mockRepository = new Mock<IClassBookingRepository>();
        _mockClassRepository = new Mock<IClassRepository>();
        _mockUserServiceClient = new Mock<IUserServiceClient>();
        _mockLogger = new Mock<ILogger<ClassBookingController>>();

        _controller = new ClassBookingController(
            _mockLogger.Object,
            _mockRepository.Object,
            _mockClassRepository.Object,
            _mockUserServiceClient.Object
        );
        
        var claims = new[]
        {
            new Claim("UserId", "2"),
            new Claim(ClaimTypes.Role, "Member")
        };

        var identity = new ClaimsIdentity(claims, "TestAuth");

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(identity)
            }
        };
        
        _mockRepository.Setup(r => r.GetAll())
            .ReturnsAsync(new List<ClassBooking>());

        _mockClassRepository.Setup(r => r.TryAddParticipant(It.IsAny<int>()))
            .ReturnsAsync(true);
    }

    [TestMethod]
    public async Task Create_ReturnsOk()
    {
        _mockUserServiceClient.Setup(u => u.GetUserAsync(classBooking.MemberId))
            .ReturnsAsync(member);
        
        _mockClassRepository
            .Setup(r => r.GetById(classBooking.ClassId))
            .ReturnsAsync(classItem);

        _mockRepository.Setup(r => r.Create(classBooking))
            .ReturnsAsync(classBooking);

        var result = await _controller.Create(classBooking);

        Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));

        _mockUserServiceClient.Verify(
            u => u.GetUserAsync(classBooking.MemberId), Times.Once);

        _mockRepository.Verify(r => r.Create(classBooking), Times.Once);
    }

    [TestMethod]
    public async Task Create_ReturnsNotFound_WhenMemberDoesNotExist()
    {
        _mockUserServiceClient.Setup(u => u.GetUserAsync(classBooking.MemberId))
            .ReturnsAsync((User?)null);

        var result = await _controller.Create(classBooking);

        Assert.IsInstanceOfType(result.Result, typeof(NotFoundObjectResult));

        _mockRepository.Verify(r => r.Create(classBooking), Times.Never);
    }

    [TestMethod]
    public async Task Create_ReturnsBadRequest_WhenUserIsNotMember()
    {
        var coach = new User(
            2,
            "Peter Jensen",
            "peter@test.dk",
            "12345678",
            "hashedpassword",
            Roles.Coach
        );

        _mockUserServiceClient.Setup(u => u.GetUserAsync(classBooking.MemberId))
            .ReturnsAsync(coach);

        var result = await _controller.Create(classBooking);

        Assert.IsInstanceOfType(result.Result, typeof(BadRequestObjectResult));

        _mockRepository.Verify(r => r.Create(classBooking), Times.Never);
    }

    [TestMethod]
    public async Task Create_ReturnsInternalServerError_WhenRepositoryFails()
    {
        _mockUserServiceClient.Setup(u => u.GetUserAsync(classBooking.MemberId))
            .ReturnsAsync(member);
        
        _mockClassRepository
            .Setup(r => r.GetById(classBooking.ClassId))
            .ReturnsAsync(classItem);

        _mockRepository.Setup(r => r.Create(classBooking))
            .ThrowsAsync(new Exception());

        var result = await _controller.Create(classBooking);

        Assert.IsInstanceOfType(result.Result, typeof(StatusCodeResult));

        Assert.AreEqual(
            500,
            ((StatusCodeResult)result.Result!).StatusCode
        );
    }

    [TestMethod]
    public async Task Create_ReturnsInternalServerError_WhenUserServiceFails()
    {
        _mockUserServiceClient.Setup(u => u.GetUserAsync(classBooking.MemberId))
            .ThrowsAsync(new Exception());

        var result = await _controller.Create(classBooking);

        Assert.IsInstanceOfType(result.Result, typeof(StatusCodeResult));

        Assert.AreEqual(
            500,
            ((StatusCodeResult)result.Result!).StatusCode
        );

        _mockRepository.Verify(r => r.Create(classBooking), Times.Never);
    }
    
    [TestMethod]
    public async Task Create_ReturnsBadRequest_WhenAlreadyBooked()
    {
        // Arrange
        _mockUserServiceClient.Setup(u => u.GetUserAsync(2))
            .ReturnsAsync(member);

        _mockClassRepository.Setup(r => r.GetById(1))
            .ReturnsAsync(classItem);

        _mockRepository.Setup(r => r.GetAll())
            .ReturnsAsync(new List<ClassBooking> { classBooking });

        // Act
        var result = await _controller.Create(classBooking);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(BadRequestObjectResult));

        _mockRepository.Verify(
            r => r.Create(It.IsAny<ClassBooking>()),
            Times.Never);
    }
    
    [TestMethod]
    public async Task Create_ReturnsBadRequest_WhenClassIsFull()
    {
        // Arrange
        classItem.Capacity = 1;

        var existingBooking = new ClassBooking(
            2, ClassBooking.BookingStatus.Booked, 1, 3);

        _mockClassRepository.Setup(r => r.TryAddParticipant(1))
            .ReturnsAsync(false);

        _mockUserServiceClient.Setup(u => u.GetUserAsync(2))
            .ReturnsAsync(member);

        _mockClassRepository.Setup(r => r.GetById(1))
            .ReturnsAsync(classItem);

        _mockRepository.Setup(r => r.GetAll())
            .ReturnsAsync(new List<ClassBooking> { existingBooking });

        // Act
        var result = await _controller.Create(classBooking);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(BadRequestObjectResult));

        _mockRepository.Verify(
            r => r.Create(It.IsAny<ClassBooking>()),
            Times.Never);
    }
    
    [TestMethod]
    public async Task Create_UpdatesParticipantCount()
    {
        // Arrange
        _mockUserServiceClient.Setup(u => u.GetUserAsync(2))
            .ReturnsAsync(member);

        _mockClassRepository.Setup(r => r.GetById(1))
            .ReturnsAsync(classItem);

        _mockRepository.Setup(r => r.Create(classBooking))
            .ReturnsAsync(classBooking);

        _mockRepository.SetupSequence(r => r.GetAll())
            .ReturnsAsync(new List<ClassBooking>())
            .ReturnsAsync(new List<ClassBooking> { classBooking });

        // Act
        var result = await _controller.Create(classBooking);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));

        _mockClassRepository.Verify(
            r => r.TryAddParticipant(1),
            Times.Once);
    }
}