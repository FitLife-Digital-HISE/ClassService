using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Models;
using Clients;
using ClassService.Controllers;
using ClassService.Repositories;
using Moq;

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
        2,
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
        _mockUserServiceClient = new Mock<IUserServiceClient>();
        _mockLogger = new Mock<ILogger<ClassBookingController>>();

        _controller = new ClassBookingController(
            _mockLogger.Object,
            _mockRepository.Object,
            _mockClassRepository.Object,
            _mockUserServiceClient.Object
        );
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
}