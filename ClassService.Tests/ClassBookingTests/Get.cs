
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Models;
using ClassService.Controllers;
using ClassService.Repositories;
using Clients;
using Moq;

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
}