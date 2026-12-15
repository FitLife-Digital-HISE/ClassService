using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Models;
using ClassService.Repositories;
using Microsoft.AspNetCore.Authorization;
using Clients;

namespace ClassService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClassController : ControllerBase
{
    private readonly ILogger<ClassController> _logger;
    private readonly IClassRepository _classRepository;
    private readonly IClassBookingRepository _classBookingRepository;
    private readonly IUserServiceClient _userServiceClient;

    public ClassController(
        ILogger<ClassController> logger,
        IClassRepository classRepository,
        IClassBookingRepository classBookingRepository,
        IUserServiceClient userServiceClient)
    {
        _logger = logger;
        _classRepository = classRepository;
        _classBookingRepository = classBookingRepository;
        _userServiceClient = userServiceClient;
    }

    [HttpGet("version")]
    public async Task<Dictionary<string, string>> GetVersion()
    {
        Dictionary<string, string> properties = new Dictionary<string, string>();

        properties.Add("service", "Class Service");

        string? version = FileVersionInfo.GetVersionInfo(typeof(Program).Assembly.Location).ProductVersion;

        properties.Add("version", version ?? "Unknown");

        try
        {
            string hostName = System.Net.Dns.GetHostName();

            System.Net.IPAddress[] ips = await System.Net.Dns.GetHostAddressesAsync(hostName);

            string ipAddress = ips.First().MapToIPv4().ToString();

            properties.Add("hosted-at-address", ipAddress);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Could not resolve IP-address");

            properties.Add("hosted-at-address", "Could not resolve IP-address");
        }

        return properties;
    }

    [HttpGet("{id:int}")]
    [Authorize]
    public async Task<ActionResult<Class>> GetById(int id)
    {
        try
        {
            Class? classItem = await _classRepository.GetById(id);

            if (classItem == null)
            {
                return NotFound();
            }

            return Ok(classItem);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting class with ID {Id}", id);
            return BadRequest();
        }
    }

    [HttpGet]
    [Authorize]
    public async Task<ActionResult<List<Class>>> GetAll()
    {
        try
        {
            List<Class> classes = await _classRepository.GetAll();
            return Ok(classes);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all classes");
            return BadRequest();
        }
    }

    [HttpPost]
    [Authorize(Roles = "Coach,Admin")]
    public async Task<ActionResult<Class>> Create(Class classItem)
    {
        try
        {
            if (!int.TryParse(User.FindFirst("UserId")?.Value, out int coachId))
            {
                return Forbid();
            }

            if (classItem.End <= classItem.Start)
            {
                return BadRequest("End must be after start");
            }

            if (!User.IsInRole("Admin"))
            {
                classItem.CoachId = coachId;
            }
            classItem.Participants = 0;

            User? coach = await _userServiceClient.GetUserAsync(classItem.CoachId);

            if (coach == null)
            {
                _logger.LogInformation("Coach with ID {CoachId} was not found", classItem.CoachId);

                return NotFound("Coach does not exist");
            }

            if (coach.Role != Roles.Coach)
            {
                _logger.LogInformation("User with ID {CoachId} is not a coach", classItem.CoachId);

                return BadRequest("User is not a coach");
            }

            Class createdClass = await _classRepository.Create(classItem);
            return Ok(createdClass);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating class");
            return StatusCode(500);
        }
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Coach,Admin")]
    public async Task<IActionResult> Update(int id, Class classItem)
    {
        try
        {
            classItem.Id = id;

            if (!int.TryParse(User.FindFirst("UserId")?.Value, out int coachId))
            {
                return Forbid();
            }

            if (classItem.End <= classItem.Start)
            {
                return BadRequest("End must be after start");
            }

            Class? existingClass = await _classRepository.GetById(id);

            if (existingClass == null)
            {
                return NotFound();
            }

            if (!User.IsInRole("Admin") && existingClass.CoachId != coachId)
            {
                return Forbid();
            }

            if (classItem.Capacity < existingClass.Participants)
            {
                return BadRequest("Capacity cannot be lower than the number of participants");
            }

            classItem.CoachId = existingClass.CoachId;
            classItem.Participants = existingClass.Participants;

            User? coach = await _userServiceClient.GetUserAsync(classItem.CoachId);

            if (coach == null)
            {
                _logger.LogInformation("Coach with ID {CoachId} was not found", classItem.CoachId);

                return NotFound("Coach does not exist");
            }

            if (coach.Role != Roles.Coach)
            {
                _logger.LogInformation("User with ID {CoachId} is not a coach", classItem.CoachId);

                return BadRequest("User is not a coach");
            }

            Class? updatedClass = await _classRepository.Update(id, classItem);

            if (updatedClass == null)
            {
                return NotFound();
            }

            return Ok(updatedClass);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating class with ID {Id}", id);
            return StatusCode(500);
        }
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Coach,Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            if (!int.TryParse(User.FindFirst("UserId")?.Value, out int coachId))
            {
                return Forbid();
            }

            Class? existingClass = await _classRepository.GetById(id);

            if (existingClass == null)
            {
                return NotFound();
            }

            if (!User.IsInRole("Admin") && existingClass.CoachId != coachId)
            {
                return Forbid();
            }

            Class? deletedClass = await _classRepository.Delete(id);

            if (deletedClass == null)
            {
                return NotFound();
            }

            await _classBookingRepository.DeleteByClassId(id);

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting class with ID {Id}", id);
            return BadRequest();
        }
    }
}
