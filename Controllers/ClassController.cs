using Microsoft.AspNetCore.Mvc;
using Models;

namespace ClassService.Controllers;

[ApiController]
[Route("[controller]")]
public class ClassController : ControllerBase
{
    private readonly ILogger<ClassController> _logger;

    public ClassController(ILogger<ClassController> logger)
    {
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Get()
    {
        _logger.LogInformation("Getting all classes");

        return Ok(new List<Class>());
    }
}