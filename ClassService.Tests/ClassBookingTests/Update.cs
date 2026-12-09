using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Models;
using ClassService.Controllers;
using ClassService.Repositories;
using Clients;
using Moq;

namespace ClassServiceTests;

[TestClass]
public class UpdateClassBooking
{
    private Mock<IClassBookingRepository> _mockRepository;
    private Mock<ILogger<ClassBookingController>> _mockLogger;
    private Mock<IUserServiceClient> _mockUserServiceClient;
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
        _mockLogger = new Mock<ILogger<ClassBookingController>>();
        _mockUserServiceClient = new Mock<IUserServiceClient>();

        _controller = new ClassBookingController(
            _mockLogger.Object,
            _mockRepository.Object,
            _mockUserServiceClient.Object);
    }

    [TestMethod]
    public async Task Update_ReturnsNoContent()
    {
        _mockUserServiceClient.Setup(u => u.GetUserAsync(classBooking.MemberId))
            .ReturnsAsync(member);

        _mockRepository.Setup(r => r.Update(1, classBooking))
            .ReturnsAsync(classBooking);

        var result = await _controller.Update(1, classBooking);

        Assert.IsInstanceOfType(result, typeof(NoContentResult));
        _mockRepository.Verify(r => r.Update(1, classBooking), Times.Once);
    }

    [TestMethod]
    public async Task Update_ReturnsNotFound()
    {
        _mockUserServiceClient.Setup(u => u.GetUserAsync(classBooking.MemberId))
            .ReturnsAsync(member);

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
    public async Task Update_ReturnsBadRequestWhenIdsDoNotMatch()
    {
        var result = await _controller.Update(2, classBooking);

        Assert.IsInstanceOfType(result, typeof(BadRequestObjectResult));

        _mockUserServiceClient.Verify(
            u => u.GetUserAsync(It.IsAny<int>()),
            Times.Never);

        _mockRepository.Verify(
            r => r.Update(It.IsAny<int>(), It.IsAny<ClassBooking>()),
            Times.Never);
    }

    [TestMethod]
    public async Task Update_ReturnsInternalServerError()
    {
        _mockUserServiceClient.Setup(u => u.GetUserAsync(classBooking.MemberId))
            .ReturnsAsync(member);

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
}