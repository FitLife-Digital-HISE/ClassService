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
    private Mock<IUserServiceClient> _mockUserServiceClient;
    private Mock<ILogger<ClassBookingController>> _mockLogger;
    private ClassBookingController _controller;

    private ClassBooking classBooking = new ClassBooking(
        1,
        BookingStatus.Booked,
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

    [TestInitialize]
    public void Setup()
    {
        _mockRepository = new Mock<IClassBookingRepository>();
        _mockUserServiceClient = new Mock<IUserServiceClient>();
        _mockLogger = new Mock<ILogger<ClassBookingController>>();

        _controller = new ClassBookingController(
            _mockLogger.Object,
            _mockRepository.Object,
            _mockUserServiceClient.Object
        );
    }

    [TestMethod]
    public async Task Create_ReturnsOk()
    {
        _mockUserServiceClient.Setup(u => u.GetUserAsync(classBooking.MemberId))
            .ReturnsAsync(member);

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