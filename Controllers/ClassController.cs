using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Net;
using Models;
using ClassService.Repositories;

namespace ClassService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClassController : ControllerBase
{
    private readonly ILogger<ClassController> _logger;
    private readonly IClassRepository _classRepository;

    public ClassController(
        ILogger<ClassController> logger,
        IClassRepository classRepository)
    {
        _logger = logger;
        _classRepository = classRepository;

        string hostName = Dns.GetHostName();
        IPAddress[] ips = Dns.GetHostAddresses(hostName);

        _logger.LogInformation("ClassService running on {HostName} with IP {IP}",
            hostName, ips.FirstOrDefault()?.ToString());
    }

    [HttpGet("version")]
    public IActionResult GetVersion()
    {
        var version = FileVersionInfo.GetVersionInfo(
            typeof(ClassController).Assembly.Location
        ).ProductVersion;

        string hostName = Dns.GetHostName();

        return Ok(new
        {
            Service = "Class Service",
            Version = version,
            HostedAt = hostName
        });
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Class>> GetById(int id)
    {
        try
        {
            Class? classItem = await _classRepository.GetById(id);

            if (classItem == null)
            {
                _logger.LogWarning("Class with ID {Id} not found", id);
                return NotFound();
            }

            return Ok(classItem);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting Class with ID {Id}", id);
            return BadRequest();
        }
    }

    [HttpGet]
    public async Task<ActionResult<List<Class>>> GetAll()
    {
        try
        {
            List<Class> classes = await _classRepository.GetAll();

            return Ok(classes);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all Classes");
            return BadRequest();
        }
    }

    [HttpPost]
    public async Task<ActionResult<Class>> Create(Class classItem)
    {
        try
        {
            Class createdClass = await _classRepository.Create(classItem);

            _logger.LogInformation("Class with ID {Id} created", createdClass.Id);

            return Ok(createdClass);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating Class");
            return StatusCode(500);
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Class classItem)
    {
        if (id != classItem.Id)
        {
            _logger.LogWarning("Class ID mismatch. Route ID: {RouteId}, Model ID: {ModelId}",
                id, classItem.Id);

            return BadRequest("ID does not match");
        }

        try
        {
            Class? updatedClass = await _classRepository.Update(id, classItem);

            if (updatedClass == null)
            {
                _logger.LogWarning("Class with ID {Id} not found", id);
                return NotFound();
            }

            _logger.LogInformation("Class with ID {Id} updated", id);

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating Class with ID {Id}", id);
            return BadRequest();
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            Class? deletedClass = await _classRepository.Delete(id);

            if (deletedClass == null)
            {
                _logger.LogWarning("Class with ID {Id} not found", id);
                return NotFound();
            }

            _logger.LogInformation("Class with ID {Id} deleted", id);

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting Class with ID {Id}", id);
            return BadRequest();
        }
    }
}