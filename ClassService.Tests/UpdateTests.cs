using Models;
using Moq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ClassService.Repositories;
using ClassServiceAlias = global::ClassService.Services.ClassService;

namespace ClassService.Tests;

[TestClass]
public class UpdateClassTests
{
    [TestMethod]
    public async Task UpdateClass_ValidClass()
    {
        // Arrange
        var mockRepository = new Mock<IClassRepository>();

        var existingClass = new Class
        {
            Id = 1,
            Title = "Class 1",
            Capacity = 20,
            Participants = 10
        };

        var updatedClass = new Class
        {
            Id = 1,
            Title = "Updated Class 1",
            Capacity = 25,
            Participants = 10,
            Start = new DateTime(2026, 12, 10, 10, 0, 0),
            End = new DateTime(2026, 12, 10, 11, 0, 0)
        };

        mockRepository
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(existingClass);

        mockRepository
            .Setup(r => r.UpdateAsync(1, updatedClass))
            .ReturnsAsync(updatedClass);

        var service = new ClassServiceAlias(mockRepository.Object);

        // Act
        var result = await service.UpdateClassAsync(1, updatedClass);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual("Updated Class 1", result.Title);
        Assert.AreEqual(25, result.Capacity);

        mockRepository.Verify(r => r.GetByIdAsync(1), Times.Once);
        mockRepository.Verify(r => r.UpdateAsync(1, updatedClass), Times.Once);
    }

    [TestMethod]
    public async Task UpdateClass_ClassNotFound()
    {
        // Arrange
        var mockRepository = new Mock<IClassRepository>();
        var updatedClass = new Class { Title = "Class 1" };

        mockRepository
            .Setup(r => r.GetByIdAsync(999))
            .ReturnsAsync((Class?)null);

        var service = new ClassServiceAlias(mockRepository.Object);

        // Act
        var result = await service.UpdateClassAsync(999, updatedClass);

        // Assert
        Assert.IsNull(result);

        mockRepository.Verify(
            r => r.UpdateAsync(It.IsAny<int>(), It.IsAny<Class>()),
            Times.Never);
    }

    [TestMethod]
    public async Task UpdateClass_MissingTitle()
    {
        // Arrange
        var mockRepository = new Mock<IClassRepository>();

        var existingClass = new Class { Id = 1 };

        var updatedClass = new Class
        {
            Title = "",
            Capacity = 20,
            Start = new DateTime(2026, 12, 10, 10, 0, 0),
            End = new DateTime(2026, 12, 10, 11, 0, 0)
        };

        mockRepository
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(existingClass);

        var service = new ClassServiceAlias(mockRepository.Object);

        // Act
        Func<Task> act = () => service.UpdateClassAsync(1, updatedClass);

        // Assert
        await Assert.ThrowsExactlyAsync<ArgumentException>(act);

        mockRepository.Verify(
            r => r.UpdateAsync(It.IsAny<int>(), It.IsAny<Class>()),
            Times.Never);
    }

    [TestMethod]
    public async Task UpdateClass_InvalidCapacity()
    {
        // Arrange
        var mockRepository = new Mock<IClassRepository>();

        var existingClass = new Class { Id = 1 };

        var updatedClass = new Class
        {
            Title = "Class 1",
            Capacity = 0,
            Start = new DateTime(2026, 12, 10, 10, 0, 0),
            End = new DateTime(2026, 12, 10, 11, 0, 0)
        };

        mockRepository
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(existingClass);

        var service = new ClassServiceAlias(mockRepository.Object);

        // Act
        Func<Task> act = () => service.UpdateClassAsync(1, updatedClass);

        // Assert
        await Assert.ThrowsExactlyAsync<ArgumentException>(act);

        mockRepository.Verify(
            r => r.UpdateAsync(It.IsAny<int>(), It.IsAny<Class>()),
            Times.Never);
    }

    [TestMethod]
    public async Task UpdateClass_CapacityBelowParticipants()
    {
        // Arrange
        var mockRepository = new Mock<IClassRepository>();

        var existingClass = new Class
        {
            Id = 1,
            Capacity = 20,
            Participants = 15
        };

        var updatedClass = new Class
        {
            Title = "Class 1",
            Capacity = 10,
            Start = new DateTime(2026, 12, 10, 10, 0, 0),
            End = new DateTime(2026, 12, 10, 11, 0, 0)
        };

        mockRepository
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(existingClass);

        var service = new ClassServiceAlias(mockRepository.Object);

        // Act
        Func<Task> act = () => service.UpdateClassAsync(1, updatedClass);

        // Assert
        await Assert.ThrowsExactlyAsync<ArgumentException>(act);

        mockRepository.Verify(
            r => r.UpdateAsync(It.IsAny<int>(), It.IsAny<Class>()),
            Times.Never);
    }

    [TestMethod]
    public async Task UpdateClass_InvalidTime()
    {
        // Arrange
        var mockRepository = new Mock<IClassRepository>();

        var existingClass = new Class { Id = 1 };

        var updatedClass = new Class
        {
            Title = "Class 1",
            Capacity = 20,
            Start = new DateTime(2026, 12, 10, 11, 0, 0),
            End = new DateTime(2026, 12, 10, 10, 0, 0)
        };

        mockRepository
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(existingClass);

        var service = new ClassServiceAlias(mockRepository.Object);

        // Act
        Func<Task> act = () => service.UpdateClassAsync(1, updatedClass);

        // Assert
        await Assert.ThrowsExactlyAsync<ArgumentException>(act);

        mockRepository.Verify(
            r => r.UpdateAsync(It.IsAny<int>(), It.IsAny<Class>()),
            Times.Never);
    }
}