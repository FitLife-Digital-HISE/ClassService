
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Models;
using ClassService.Controllers;
using ClassService.Repositories;
using Controllers;
using Moq;

namespace ClassServiceTests;

[TestClass]
public class UpdateClassBooking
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
    public async Task Update_ReturnsNoContent()
    {
        _mockRepository.Setup(r => r.Update(1, classBooking))
            .ReturnsAsync(classBooking);

        var result = await _controller.Update(1, classBooking);

        Assert.IsInstanceOfType(result, typeof(NoContentResult));
        _mockRepository.Verify(r => r.Update(1, classBooking), Times.Once);
    }

    [TestMethod]
    public async Task Update_ReturnsNotFound()
    {
        _mockRepository.Setup(r => r.Update(1, classBooking))
            .ReturnsAsync((ClassBooking?)null);

        var result = await _controller.Update(1, classBooking);

        Assert.IsInstanceOfType(result, typeof(NotFoundResult));
    }

    [TestMethod]
    public async Task Update_ReturnsBadRequestWhenIdsDoNotMatch()
    {
        var result = await _controller.Update(2, classBooking);

        Assert.IsInstanceOfType(result, typeof(BadRequestObjectResult));

        _mockRepository.Verify(
            r => r.Update(It.IsAny<int>(), It.IsAny<ClassBooking>()),
            Times.Never);
    }

    [TestMethod]
    public async Task Update_ReturnsBadRequest()
    {
        _mockRepository.Setup(r => r.Update(1, classBooking))
            .ThrowsAsync(new Exception());

        var result = await _controller.Update(1, classBooking);

        Assert.IsInstanceOfType(result, typeof(BadRequestResult));
    }
}
