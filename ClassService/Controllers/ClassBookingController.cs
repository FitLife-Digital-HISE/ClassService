using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Models;
using ClassService.Repositories;
using Microsoft.AspNetCore.Authorization;
using Clients;

namespace ClassService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClassBookingController : ControllerBase
{
    private readonly ILogger<ClassBookingController> _logger;
    private readonly IClassBookingRepository _classBookingRepository;
    private readonly IClassRepository _classRepository;
    private readonly IUserServiceClient _userServiceClient;

    public ClassBookingController(
        ILogger<ClassBookingController> logger,
        IClassBookingRepository classBookingRepository,
        IClassRepository classRepository,
        IUserServiceClient userServiceClient)
    {
        _logger = logger;
        _classBookingRepository = classBookingRepository;
        _classRepository = classRepository;
        _userServiceClient = userServiceClient;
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
    [Authorize]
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
    [Authorize]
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
    [Authorize]
    public async Task<ActionResult<ClassBooking>> Create(ClassBooking classBooking)
    {
        try
        {
            var member = await _userServiceClient.GetUserAsync(classBooking.MemberId);

            if (member == null)
            {
                _logger.LogError(
                    "Cannot create booking. Member with ID {MemberId} does not exist",
                    classBooking.MemberId);

                return NotFound("Member does not exist");
            }
            
            if (member.Role != Roles.Member)
            {
                _logger.LogError(
                    "Cannot create booking. User with ID {MemberId} is not a member",
                    classBooking.MemberId);

                return BadRequest("User is not a member");
            }
            
            var classItem = await _classRepository.GetById(classBooking.ClassId);

            if (classItem == null)
            {
                _logger.LogError(
                    "Cannot create booking. Class with ID {ClassId} does not exist",
                    classBooking.ClassId);

                return NotFound("Class does not exist");
            }
            var createdBooking = await _classBookingRepository.Create(classBooking);
            
            _logger.LogInformation(
                "Class booking created successfully for member with ID {MemberId}",
                classBooking.MemberId);
            
            return Ok(createdBooking);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating classbooking");
            return StatusCode(500);
        }
    }

    [HttpPut("{id:int}")]
    [Authorize]
    public async Task<IActionResult> Update(int id, ClassBooking classBooking)
    {
        try
        {
            var member = await _userServiceClient.GetUserAsync(classBooking.MemberId);

            if (member == null)
            {
                _logger.LogInformation("Member with ID {MemberId} was not found", classBooking.MemberId);
                return NotFound("Member does not exist");
            }

            if (member.Role != Roles.Member)
            {
                _logger.LogInformation("User with ID {MemberId} is not a member", classBooking.MemberId);
                return BadRequest("User is not a member");
            }
            
            var classItem = await _classRepository.GetById(classBooking.ClassId);

            if (classItem == null)
            {
                _logger.LogError(
                    "Cannot update booking. Class with ID {ClassId} does not exist",
                    classBooking.ClassId);

                return NotFound("Class does not exist");
            }
            var updatedBooking = await _classBookingRepository.Update(id, classBooking);

            if (updatedBooking == null)
            {
                _logger.LogInformation("Class booking with ID {Id} was not found", id);
                return NotFound();
            }
            _logger.LogInformation("Successfully updated class booking with ID {Id}", id);
            return Ok(updatedBooking);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating class booking with ID {Id}", id);
            return StatusCode(500);
        }
    }

    [HttpDelete("{id:int}")]
    [Authorize]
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