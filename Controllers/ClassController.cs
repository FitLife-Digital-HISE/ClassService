using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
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
    
    [HttpGet("version")]
    public IActionResult GetVersion()
    {
        var version = FileVersionInfo
            .GetVersionInfo(typeof(Program).Assembly.Location)
            .ProductVersion;

        return Ok(new
        {
            Service = "ClassService",
            Version = version
        });
    }
    
    [HttpGet]
    public IActionResult Get()
    {
        _logger.LogInformation("Getting all classes");

        return Ok(new List<Class>());
    }
}