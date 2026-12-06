using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Models;
using ClassService.Controllers;
using ClassService.Repositories;
using Controllers;
using Moq;

namespace ClassServiceTests;

[TestClass]
public class DeleteClassBooking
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
    public async Task Delete_ReturnsNoContent()
    {
        _mockRepository.Setup(r => r.Delete(1))
            .ReturnsAsync(classBooking);

        var result = await _controller.Delete(1);

        Assert.IsInstanceOfType(result, typeof(NoContentResult));
        _mockRepository.Verify(r => r.Delete(1), Times.Once);
    }

    [TestMethod]
    public async Task Delete_ReturnsNotFound()
    {
        _mockRepository.Setup(r => r.Delete(1))
            .ReturnsAsync((ClassBooking?)null);

        var result = await _controller.Delete(1);

        Assert.IsInstanceOfType(result, typeof(NotFoundResult));
    }

    [TestMethod]
    public async Task Delete_ReturnsBadRequest()
    {
        _mockRepository.Setup(r => r.Delete(1))
            .ThrowsAsync(new Exception());

        var result = await _controller.Delete(1);

        Assert.IsInstanceOfType(result, typeof(BadRequestResult));
    }
}