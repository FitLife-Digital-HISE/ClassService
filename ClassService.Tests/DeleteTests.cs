using Models;
using Moq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ClassService.Repositories;
using ClassServiceAlias = global::ClassService.Services.ClassService;

namespace ClassService.Tests;

[TestClass]
public class DeleteClassTests
{
    [TestMethod]
    public async Task DeleteClass_ValidClass()
    {
        // Arrange
        var mockRepository = new Mock<IClassRepository>();

        var existingClass = new Class
        {
            Id = 1,
            Title = "Class 1",
            Participants = 0
        };

        mockRepository
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(existingClass);

        mockRepository
            .Setup(r => r.DeleteAsync(1))
            .ReturnsAsync(true);

        var service = new ClassServiceAlias(mockRepository.Object);

        // Act
        var result = await service.DeleteClassAsync(1);

        // Assert
        Assert.IsTrue(result);

        mockRepository.Verify(r => r.GetByIdAsync(1), Times.Once);
        mockRepository.Verify(r => r.DeleteAsync(1), Times.Once);
    }

    [TestMethod]
    public async Task DeleteClass_ClassNotFound()
    {
        // Arrange
        var mockRepository = new Mock<IClassRepository>();

        mockRepository
            .Setup(r => r.GetByIdAsync(999))
            .ReturnsAsync((Class?)null);

        var service = new ClassServiceAlias(mockRepository.Object);

        // Act
        var result = await service.DeleteClassAsync(999);

        // Assert
        Assert.IsFalse(result);

        mockRepository.Verify(
            r => r.DeleteAsync(It.IsAny<int>()),
            Times.Never);
    }

    [TestMethod]
    public async Task DeleteClass_ClassWithParticipants()
    {
        // Arrange
        var mockRepository = new Mock<IClassRepository>();

        var existingClass = new Class
        {
            Id = 1,
            Title = "Class 1",
            Participants = 10
        };

        mockRepository
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(existingClass);

        var service = new ClassServiceAlias(mockRepository.Object);

        // Act
        Func<Task> act = () => service.DeleteClassAsync(1);

        // Assert
        await Assert.ThrowsExactlyAsync<InvalidOperationException>(act);

        mockRepository.Verify(
            r => r.DeleteAsync(It.IsAny<int>()),
            Times.Never);
    }
}