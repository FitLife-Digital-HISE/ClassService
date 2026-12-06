using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Net;
using ClassService.Repositories;
using Models;

namespace Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClassBookingController : ControllerBase
{
    private ILogger<ClassBookingController> _logger;
    private IClassBookingRepository _classBookingRepository;

    public ClassBookingController(
        ILogger<ClassBookingController> logger,
        IClassBookingRepository classBookingRepository)
    {
        _logger = logger;
        _classBookingRepository = classBookingRepository;

        string hostName = Dns.GetHostName();
        IPAddress[] ips = Dns.GetHostAddresses(hostName);

        _logger.LogInformation("ClassBookingService running on {HostName} with IP {IP}",
            hostName, ips.FirstOrDefault()?.ToString());
    }

    [HttpGet("version")]
    public IActionResult GetVersion()
    {
        var version = FileVersionInfo.GetVersionInfo(
            typeof(ClassBookingController).Assembly.Location
        ).ProductVersion;

        string hostName = Dns.GetHostName();

        return Ok(new
        {
            Service = "ClassBooking Service",
            Version = version,
            HostedAt = hostName
        });
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClassBooking>> GetById(int id)
    {
        try
        {
            ClassBooking? classBooking = await _classBookingRepository.GetById(id);

            if (classBooking == null)
            {
                _logger.LogWarning("ClassBooking with ID {Id} not found", id);
                return NotFound();
            }

            return Ok(classBooking);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting ClassBooking with ID {Id}", id);
            return BadRequest();
        }
    }

    [HttpGet]
    public async Task<ActionResult<List<ClassBooking>>> GetAll()
    {
        try
        {
            List<ClassBooking> classBookings = await _classBookingRepository.GetAll();

            return Ok(classBookings);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all ClassBookings");
            return BadRequest();
        }
    }

    [HttpPost]
    public async Task<ActionResult<ClassBooking>> Create(ClassBooking classBooking)
    {
        try
        {
            ClassBooking createdClassBooking = await _classBookingRepository.Create(classBooking);

            _logger.LogInformation("ClassBooking with ID {Id} created", createdClassBooking.Id);

            return Ok(createdClassBooking);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating ClassBooking");
            return StatusCode(500);
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ClassBooking classBooking)
    {
        if (id != classBooking.Id)
        {
            _logger.LogWarning("ClassBooking ID mismatch. Route ID: {RouteId}, Model ID: {ModelId}",
                id, classBooking.Id);

            return BadRequest("ID does not match");
        }

        try
        {
            ClassBooking? updatedClassBooking =
                await _classBookingRepository.Update(id, classBooking);

            if (updatedClassBooking == null)
            {
                _logger.LogWarning("ClassBooking with ID {Id} not found", id);
                return NotFound();
            }

            _logger.LogInformation("ClassBooking with ID {Id} updated", id);

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating ClassBooking with ID {Id}", id);
            return BadRequest();
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            ClassBooking? deletedClassBooking = await _classBookingRepository.Delete(id);

            if (deletedClassBooking == null)
            {
                _logger.LogWarning("ClassBooking with ID {Id} not found", id);
                return NotFound();
            }

            _logger.LogInformation("ClassBooking with ID {Id} deleted", id);

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting ClassBooking with ID {Id}", id);
            return BadRequest();
        }
    }
}