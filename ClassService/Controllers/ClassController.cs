using ClassService.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Models;

namespace ClassService.Controllers;

[ApiController]
[Route("[controller]")]
public class ClassController : ControllerBase
{
    private readonly ILogger<ClassController> _logger;
    private readonly Services.ClassService _classService;

    public ClassController(
        ILogger<ClassController> logger,
        Services.ClassService classService)
    {
        _logger = logger;
        _classService = classService;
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
    public async Task<IActionResult> GetAllClasses()
    {
        _logger.LogInformation("Getting all classes");

        var classes = await _classService.GetAllClassesAsync();

        return Ok(classes);
    }
    
    [HttpGet("{id}")]
    public async Task<IActionResult> GetClassById(int id)
    {
        _logger.LogInformation("Getting class with ID {Id}", id);

        var existingClass = await _classService.GetClassByIdAsync(id);

        if (existingClass == null)
        {
            return NotFound("Class not found.");
        }

        return Ok(existingClass);
    }

    [HttpPost]
    public async Task<IActionResult> CreateClass(Class newClass)
    {
        _logger.LogInformation("Creating a new class");

        try
        {
            var createdClass = await _classService.CreateClassAsync(newClass);

            return StatusCode(201, createdClass);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
    
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateClass(int id, Class updatedClass)
    {
        _logger.LogInformation("Updating class with ID {Id}", id);

        try
        {
            var result = await _classService.UpdateClassAsync(id, updatedClass);

            if (result == null)
            {
                return NotFound("Class not found.");
            }

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
    
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteClass(int id)
    {
        _logger.LogInformation("Deleting class with ID {Id}", id);

        try
        {
            var deleted = await _classService.DeleteClassAsync(id);

            if (!deleted)
            {
                return NotFound("Class not found.");
            }

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }
}