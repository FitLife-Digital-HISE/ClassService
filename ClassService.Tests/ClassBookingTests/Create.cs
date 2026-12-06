using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Models;
using ClassService.Controllers;
using ClassService.Repositories;
using Controllers;
using Moq;

namespace ClassServiceTests;

[TestClass]
public class CreateClassBooking
{
    private Mock<IClassBookingRepository> _mockRepository;
    private Mock<ILogger<ClassBookingController>> _mockLogger;
    private ClassBookingController _controller;

    private ClassBooking classBooking = new ClassBooking
    {
        Id = 1,
        Status = BookingStatus.Booked,
        ClassId = 1,
        MemberId = 2
    };

    [TestInitialize]
    public void Setup()
    {
        _mockRepository = new Mock<IClassBookingRepository>();
        _mockLogger = new Mock<ILogger<ClassBookingController>>();
        _controller = new ClassBookingController(
            _mockLogger.Object, _mockRepository.Object);
    }

    [TestMethod]
    public async Task Create_ReturnsOk()
    {
        _mockRepository.Setup(r => r.Create(classBooking))
            .ReturnsAsync(classBooking);

        var result = await _controller.Create(classBooking);

        Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));
        _mockRepository.Verify(r => r.Create(classBooking), Times.Once);
    }

    [TestMethod]
    public async Task Create_ReturnsInternalServerError()
    {
        _mockRepository.Setup(r => r.Create(classBooking))
            .ThrowsAsync(new Exception());

        var result = await _controller.Create(classBooking);

        Assert.IsInstanceOfType(result.Result, typeof(ObjectResult));
        Assert.AreEqual(500, ((ObjectResult)result.Result!).StatusCode);
    }
}