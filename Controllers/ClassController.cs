using Microsoft.AspNetCore.Mvc;
using Models;
using ClassServiceAlias = ClassService.Services.ClassService;

namespace ClassService.Controllers;

[ApiController]
[Route("[controller]")]
public class ClassController : ControllerBase
{
    private readonly ILogger<ClassController> _logger;
    private readonly ClassServiceAlias _classService;

    public ClassController(
        ILogger<ClassController> logger,
        ClassServiceAlias classService)
    {
        _logger = logger;
        _classService = classService;
    }

    [HttpGet]
    public IActionResult Get()
    {
        _logger.LogInformation("Getting all classes");

        return Ok(new List<Class>());
    }

    [HttpPost]
    public async Task<IActionResult> CreateClass(Class newClass)
    {
        _logger.LogInformation("Creating a new class");

        var createdClass = await _classService.CreateClassAsync(newClass);

        return StatusCode(201, createdClass);
    }
}