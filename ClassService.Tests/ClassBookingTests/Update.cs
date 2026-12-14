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
public class UpdateClassBooking
{
    private Mock<IClassBookingRepository> _mockRepository;
    private Mock<IClassRepository> _mockClassRepository;
    private Mock<ILogger<ClassBookingController>> _mockLogger;
    private Mock<IUserServiceClient> _mockUserServiceClient;
    private ClassBookingController _controller;

    private ClassBooking classBooking = new ClassBooking(
        1,
        ClassBooking.BookingStatus.Cancelled,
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
        new DateTime(2026, 12, 10, 10, 0, 0),
        new DateTime(2026, 12, 10, 11, 0, 0),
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
        _mockLogger = new Mock<ILogger<ClassBookingController>>();
        _mockUserServiceClient = new Mock<IUserServiceClient>();

        _controller = new ClassBookingController(
            _mockLogger.Object,
            _mockRepository.Object,
            _mockClassRepository.Object,
            _mockUserServiceClient.Object);
        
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
        
        _mockRepository.Setup(r => r.GetById(1))
            .ReturnsAsync(new ClassBooking(
                1, ClassBooking.BookingStatus.Booked, 1, 2));

        _mockRepository.Setup(r => r.GetAll())
            .ReturnsAsync(new List<ClassBooking>());
    }

    [TestMethod]
    public async Task Update_ReturnsOk()
    {
        _mockUserServiceClient.Setup(u => u.GetUserAsync(classBooking.MemberId))
            .ReturnsAsync(member);
        
        _mockClassRepository.Setup(r => r.GetById(classBooking.ClassId))
            .ReturnsAsync(classItem);

        _mockRepository.Setup(r => r.Update(1, classBooking))
            .ReturnsAsync(classBooking);

        var result = await _controller.Update(1, classBooking);

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        _mockRepository.Verify(r => r.Update(1, classBooking), Times.Once);
    }

    [TestMethod]
    public async Task Update_ReturnsNotFound()
    {
        _mockUserServiceClient.Setup(u => u.GetUserAsync(classBooking.MemberId))
            .ReturnsAsync(member);
        
        _mockClassRepository.Setup(r => r.GetById(classBooking.ClassId))
            .ReturnsAsync(classItem);

        _mockRepository.Setup(r => r.Update(1, classBooking))
            .ReturnsAsync((ClassBooking?)null);

        var result = await _controller.Update(1, classBooking);

        Assert.IsInstanceOfType(result, typeof(NotFoundResult));
    }

    [TestMethod]
    public async Task Update_ReturnsNotFound_WhenMemberDoesNotExist()
    {
        _mockUserServiceClient.Setup(u => u.GetUserAsync(classBooking.MemberId))
            .ReturnsAsync((User?)null);

        var result = await _controller.Update(1, classBooking);

        Assert.IsInstanceOfType(result, typeof(NotFoundObjectResult));

        _mockRepository.Verify(
            r => r.Update(It.IsAny<int>(), It.IsAny<ClassBooking>()),
            Times.Never);
    }

    [TestMethod]
    public async Task Update_ReturnsBadRequest_WhenUserIsNotMember()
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

        var result = await _controller.Update(1, classBooking);

        Assert.IsInstanceOfType(result, typeof(BadRequestObjectResult));

        _mockRepository.Verify(
            r => r.Update(It.IsAny<int>(), It.IsAny<ClassBooking>()),
            Times.Never);
    }

    [TestMethod]
    public async Task Update_ReturnsInternalServerError()
    {
        _mockUserServiceClient.Setup(u => u.GetUserAsync(classBooking.MemberId))
            .ReturnsAsync(member);
        
        _mockClassRepository.Setup(r => r.GetById(classBooking.ClassId))
            .ReturnsAsync(classItem);

        _mockRepository.Setup(r => r.Update(1, classBooking))
            .ThrowsAsync(new Exception());

        var result = await _controller.Update(1, classBooking);

        Assert.IsInstanceOfType(result, typeof(StatusCodeResult));
        Assert.AreEqual(500, ((StatusCodeResult)result).StatusCode);
    }

    [TestMethod]
    public async Task Update_ReturnsInternalServerError_WhenUserServiceFails()
    {
        _mockUserServiceClient.Setup(u => u.GetUserAsync(classBooking.MemberId))
            .ThrowsAsync(new Exception());

        var result = await _controller.Update(1, classBooking);

        Assert.IsInstanceOfType(result, typeof(StatusCodeResult));
        Assert.AreEqual(500, ((StatusCodeResult)result).StatusCode);

        _mockRepository.Verify(
            r => r.Update(It.IsAny<int>(), It.IsAny<ClassBooking>()),
            Times.Never);
    }
    
    [TestMethod]
    public async Task Update_UpdatesParticipantCount()
    {
        // Arrange
        _mockUserServiceClient.Setup(u => u.GetUserAsync(2))
            .ReturnsAsync(member);

        _mockClassRepository.Setup(r => r.GetById(1))
            .ReturnsAsync(classItem);

        _mockRepository.Setup(r => r.Update(1, classBooking))
            .ReturnsAsync(classBooking);

        _mockRepository.Setup(r => r.GetAll())
            .ReturnsAsync(new List<ClassBooking> { classBooking });

        // Act
        var result = await _controller.Update(1, classBooking);

        // Assert
        Assert.IsInstanceOfType(result, typeof(OkObjectResult));

        _mockClassRepository.Verify(
            r => r.UpdateParticipants(1, 0),
            Times.Once);
    }
    
    [TestMethod]
    public async Task Update_ReturnsForbidden_WhenMemberIsNotOwner()
    {
        // Arrange
        var otherBooking = new ClassBooking(
            1, ClassBooking.BookingStatus.Booked, 1, 3);

        _mockRepository.Setup(r => r.GetById(1))
            .ReturnsAsync(otherBooking);

        // Act
        var result = await _controller.Update(1, classBooking);

        // Assert
        Assert.IsInstanceOfType(result, typeof(ForbidResult));

        _mockRepository.Verify(
            r => r.Update(It.IsAny<int>(), It.IsAny<ClassBooking>()),
            Times.Never);
    }
}
