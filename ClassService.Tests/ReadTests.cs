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
}