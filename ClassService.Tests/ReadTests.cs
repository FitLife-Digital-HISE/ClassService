using Models;
using Moq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ClassService.Repositories;
using ClassServiceAlias = global::ClassService.Services.ClassService;

namespace ClassService.Tests;

[TestClass]
public class ReadClassTests
{
    [TestMethod]
    public async Task GetAllClasses_ReturnsAllClasses()
    {
        // Arrange
        var mockRepository = new Mock<IClassRepository>();

        var classes = new List<Class>
        {
            new Class { Id = 1, Title = "Class 1" },
            new Class { Id = 2, Title = "Class 2" }
        };

        mockRepository
            .Setup(r => r.GetAllAsync())
            .ReturnsAsync(classes);

        var service = new ClassServiceAlias(mockRepository.Object);

        // Act
        var result = await service.GetAllClassesAsync();

        // Assert
        Assert.AreEqual(2, result.Count);
        Assert.AreEqual("Class 1", result[0].Title);
        Assert.AreEqual("Class 2", result[1].Title);

        mockRepository.Verify(
            r => r.GetAllAsync(), Times.Once);
    }
    
    [TestMethod]
    public async Task GetAllClasses_ReturnsEmptyList()
    {
        // Arrange
        var mockRepository = new Mock<IClassRepository>();

        mockRepository
            .Setup(r => r.GetAllAsync())
            .ReturnsAsync(new List<Class>());

        var service = new ClassServiceAlias(mockRepository.Object);

        // Act
        var result = await service.GetAllClassesAsync();

        // Assert
        Assert.AreEqual(0, result.Count);

        mockRepository.Verify(
            r => r.GetAllAsync(), Times.Once);
    }
    
    [TestMethod]
    public async Task GetClassById_ClassFound()
    {
        // Arrange
        var mockRepository = new Mock<IClassRepository>();

        var existingClass = new Class
        {
            Id = 1,
            Title = "Class 1"
        };

        mockRepository
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(existingClass);

        var service = new ClassServiceAlias(mockRepository.Object);

        // Act
        var result = await service.GetClassByIdAsync(1);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(1, result.Id);
        Assert.AreEqual("Class 1", result.Title);

        mockRepository.Verify(
            r => r.GetByIdAsync(1), Times.Once);
    }
    
    [TestMethod]
    public async Task GetClassById_ClassNotFound()
    {
        // Arrange
        var mockRepository = new Mock<IClassRepository>();

        mockRepository
            .Setup(r => r.GetByIdAsync(999))
            .ReturnsAsync((Class?)null);

        var service = new ClassServiceAlias(mockRepository.Object);

        // Act
        var result = await service.GetClassByIdAsync(999);

        // Assert
        Assert.IsNull(result);

        mockRepository.Verify(
            r => r.GetByIdAsync(999), Times.Once);
    }
}