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
public class GetClassBooking
{
    private Mock<IClassBookingRepository> _mockRepository;
    private Mock<IClassRepository> _mockClassRepository;
    private Mock<ILogger<ClassBookingController>> _mockLogger;
    private ClassBookingController _controller;
    private Mock<IUserServiceClient> _mockUserServiceClient;

    private ClassBooking classBooking = new ClassBooking(1, ClassBooking.BookingStatus.Booked, 1, 2);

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
    }

    [TestMethod]
    public async Task GetById_ReturnsOk()
    {
        _mockRepository.Setup(r => r.GetById(1))
            .ReturnsAsync(classBooking);

        var result = await _controller.GetById(1);

        Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));
        _mockRepository.Verify(r => r.GetById(1), Times.Once);
    }

    [TestMethod]
    public async Task GetById_ReturnsNotFound()
    {
        _mockRepository.Setup(r => r.GetById(1))
            .ReturnsAsync((ClassBooking?)null);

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
        var bookings = new List<ClassBooking> { classBooking };

        _mockRepository.Setup(r => r.GetAll())
            .ReturnsAsync(bookings);

        var result = await _controller.GetAll();

        Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));
        _mockRepository.Verify(r => r.GetAll(), Times.Once);
    }

    [TestMethod]
    public async Task GetAll_ReturnsEmptyList()
    {
        _mockRepository.Setup(r => r.GetAll())
            .ReturnsAsync(new List<ClassBooking>());

        var result = await _controller.GetAll();

        Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));

        var okResult = (OkObjectResult)result.Result!;
        Assert.AreEqual(0, ((List<ClassBooking>)okResult.Value!).Count);
    }

    [TestMethod]
    public async Task GetAll_ReturnsBadRequest()
    {
        _mockRepository.Setup(r => r.GetAll())
            .ThrowsAsync(new Exception());

        var result = await _controller.GetAll();

        Assert.IsInstanceOfType(result.Result, typeof(BadRequestResult));
    }
    
    [TestMethod]
    public async Task GetById_ReturnsForbidden_WhenMemberIsNotOwner()
    {
        // Arrange
        classBooking.MemberId = 3;

        _mockRepository.Setup(r => r.GetById(1))
            .ReturnsAsync(classBooking);

        // Act
        var result = await _controller.GetById(1);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(ForbidResult));
    }
    
    // Verifies that a member only receives their own bookings.
    [TestMethod]
    public async Task GetAll_ReturnsOnlyOwnBookings()
    {
        // Arrange
        var otherBooking = new ClassBooking(
            2, ClassBooking.BookingStatus.Booked, 1, 3);

        var bookings = new List<ClassBooking>
        {
            classBooking,
            otherBooking
        };

        _mockRepository.Setup(r => r.GetAll())
            .ReturnsAsync(bookings);

        // Act
        var result = await _controller.GetAll();

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));

        var okResult = (OkObjectResult)result.Result!;
        var returnedBookings = (List<ClassBooking>)okResult.Value!;

        Assert.AreEqual(1, returnedBookings.Count);
        Assert.AreEqual(2, returnedBookings[0].MemberId);
    }
}