using Models;
using Moq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ClassService.Repositories;
using ClassService.Services;

namespace CreateClassTests.Tests;

[TestClass]
public class ClassServiceTests
{
    [TestMethod]
    public async Task CreateClass_ValidClass()
    {
        // Arrange
        var mockRepository = new Mock<IClassRepository>();

        var newClass = new Class
        {
            Title = "Class 1",
            Capacity = 20,
            Participants = 5,
            Start = new DateTime(2026, 12, 10, 10, 0, 0),
            End = new DateTime(2026, 12, 10, 11, 0, 0)
        };

        mockRepository
            .Setup(r => r.CreateAsync(It.IsAny<Class>()))
            .ReturnsAsync(newClass);

        var service = new ClassService.Services.ClassService(mockRepository.Object);

        // Act
        var result = await service.CreateClassAsync(newClass);

        // Assert
        Assert.AreEqual("Class 1", result.Title);
        Assert.AreEqual(0, result.Participants);
        Assert.AreEqual(0, result.ClassBookings.Count);

        mockRepository.Verify(
            r => r.CreateAsync(newClass), Times.Once);
    }
    
    [TestMethod]
    public async Task CreateClass_InvalidCapacity()
    {
        // Arrange
        var mockRepository = new Mock<IClassRepository>();
        var service = new ClassService.Services.ClassService(mockRepository.Object);

        var newClass = new Class
        {
            Title = "Class 1",
            Capacity = 0,
            Start = new DateTime(2026, 12, 10, 10, 0, 0),
            End = new DateTime(2026, 12, 10, 11, 0, 0)
        };

        // Act & Assert
        await Assert.ThrowsExactlyAsync<ArgumentException>(
            () => service.CreateClassAsync(newClass));

        mockRepository.Verify(
            r => r.CreateAsync(It.IsAny<Class>()), Times.Never);
    }
    
    [TestMethod]
    public async Task CreateClass_MissingTitle()
    {
        // Arrange
        var mockRepository = new Mock<IClassRepository>();
        var service = new ClassService.Services.ClassService(mockRepository.Object);

        var newClass = new Class
        {
            Title = "",
            Capacity = 20,
            Start = new DateTime(2026, 12, 10, 10, 0, 0),
            End = new DateTime(2026, 12, 10, 11, 0, 0)
        };

        // Act & Assert
        await Assert.ThrowsExactlyAsync<ArgumentException>(
            () => service.CreateClassAsync(newClass));

        mockRepository.Verify(
            r => r.CreateAsync(It.IsAny<Class>()), Times.Never);
    }
    
    [TestMethod]
    public async Task CreateClass_InvalidTime()
    {
        // Arrange
        var mockRepository = new Mock<IClassRepository>();
        var service = new ClassService.Services.ClassService(mockRepository.Object);

        var newClass = new Class
        {
            Title = "Class 1",
            Capacity = 20,
            Start = new DateTime(2026, 12, 10, 11, 0, 0),
            End = new DateTime(2026, 12, 10, 10, 0, 0)
        };

        // Act & Assert
        await Assert.ThrowsExactlyAsync<ArgumentException>(
            () => service.CreateClassAsync(newClass));

        mockRepository.Verify(
            r => r.CreateAsync(It.IsAny<Class>()), Times.Never);
    }
}