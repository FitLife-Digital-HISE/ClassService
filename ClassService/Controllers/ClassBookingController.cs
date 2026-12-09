using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Models;
using ClassService.Repositories;

namespace ClassService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClassBookingController : ControllerBase
{
    private readonly ILogger<ClassBookingController> _logger;
    private readonly IClassBookingRepository _classBookingRepository;

    public ClassBookingController(
        ILogger<ClassBookingController> logger,
        IClassBookingRepository classBookingRepository)
    {
        _logger = logger;
        _classBookingRepository = classBookingRepository;
    }
    
    [HttpGet("version")]
    public async Task<Dictionary<string, string>> GetVersion()
    {
        var properties = new Dictionary<string, string>();

        properties.Add("service", "Class Service");

        var version = FileVersionInfo.GetVersionInfo(
            typeof(Program).Assembly.Location
        ).ProductVersion;

        properties.Add("version", version ?? "Unknown");

        try
        {
            var hostName = System.Net.Dns.GetHostName();

            var ips = await System.Net.Dns.GetHostAddressesAsync(hostName);

            var ipAddress = ips.First().MapToIPv4().ToString();

            properties.Add("hosted-at-address", ipAddress);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Could not resolve IP-address");

            properties.Add(
                "hosted-at-address",
                "Could not resolve IP-address"
            );
        }

        return properties;
    }


    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClassBooking>> GetById(int id)
    {
        try
        {
            var classBooking = await _classBookingRepository.GetById(id);

            if (classBooking == null)
            {
                return NotFound();
            }

            return Ok(classBooking);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting class booking with ID {Id}", id);
            return BadRequest();
        }
    }

    [HttpGet]
    public async Task<ActionResult<List<ClassBooking>>> GetAll()
    {
        try
        {
            var classBookings = await _classBookingRepository.GetAll();
            return Ok(classBookings);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all class bookings");
            return BadRequest();
        }
    }

    [HttpPost]
    public async Task<ActionResult<ClassBooking>> Create(ClassBooking classBooking)
    {
        try
        {
            var createdBooking = await _classBookingRepository.Create(classBooking);
            return Ok(createdBooking);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating class booking");
            return StatusCode(500);
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ClassBooking classBooking)
    {
        if (id != classBooking.Id)
        {
            return BadRequest("ID does not match");
        }

        try
        {
            var updatedBooking = await _classBookingRepository.Update(id, classBooking);

            if (updatedBooking == null)
            {
                return NotFound();
            }

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating class booking with ID {Id}", id);
            return BadRequest();
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var deletedBooking = await _classBookingRepository.Delete(id);

            if (deletedBooking == null)
            {
                return NotFound();
            }

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting class booking with ID {Id}", id);
            return BadRequest();
        }
    }
}