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
    [Authorize(Roles = "Member,Coach,Admin")]
    public async Task<ActionResult<ClassBooking>> GetById(int id)
    {
        try
        {
            if (!int.TryParse(User.FindFirst("UserId")?.Value, out int userId))
            {
                return Forbid();
            }

            ClassBooking? classBooking = await _classBookingRepository.GetById(id);

            if (classBooking == null)
            {
                return NotFound();
            }

            if (User.IsInRole("Member") && classBooking.MemberId != userId)
            {
                return Forbid();
            }

            if (User.IsInRole("Coach"))
            {
                Class? classItem = await _classRepository.GetById(classBooking.ClassId);

                if (classItem == null || classItem.CoachId != userId)
                {
                    return Forbid();
                }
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
    [Authorize(Roles = "Member,Coach,Admin")]
    public async Task<ActionResult<List<ClassBooking>>> GetAll()
    {
        try
        {
            if (!int.TryParse(User.FindFirst("UserId")?.Value, out int userId))
            {
                return Forbid();
            }

            List<ClassBooking> classBookings = await _classBookingRepository.GetAll();

            if (User.IsInRole("Member"))
            {
                classBookings = classBookings.Where(b => b.MemberId == userId).ToList();
            }
            else if (User.IsInRole("Coach"))
            {
                List<Class> classes = await _classRepository.GetAll();

                List<int> coachClassIds = classes.Where(c => c.CoachId == userId).Select(c => c.Id).ToList();

                classBookings = classBookings.Where(b => coachClassIds.Contains(b.ClassId)).ToList();
            }

            return Ok(classBookings);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all class bookings");
            return BadRequest();
        }
    }

    [HttpPost]
    [Authorize(Roles = "Member,Admin")]
    public async Task<ActionResult<ClassBooking>> Create(ClassBooking classBooking)
    {
        try
        {
            if (!int.TryParse(User.FindFirst("UserId")?.Value, out int memberId))
            {
                return Forbid();
            }

            if (!User.IsInRole("Admin"))
            {
                classBooking.MemberId = memberId;
            }
            classBooking.Status = ClassBooking.BookingStatus.Booked;

            User? member = await _userServiceClient.GetUserAsync(classBooking.MemberId);

            if (member == null)
            {
                _logger.LogError("Cannot create booking. Member with ID {MemberId} does not exist", classBooking.MemberId);

                return NotFound("Member does not exist");
            }

            if (member.Role != Roles.Member)
            {
                _logger.LogError("Cannot create booking. User with ID {MemberId} is not a member", classBooking.MemberId);

                return BadRequest("User is not a member");
            }

            Class? classItem = await _classRepository.GetById(classBooking.ClassId);

            if (classItem == null)
            {
                _logger.LogError("Cannot create booking. Class with ID {ClassId} does not exist", classBooking.ClassId);

                return NotFound("Class does not exist");
            }

            if (classItem.Start <= DateTime.UtcNow)
            {
                return BadRequest("Class has already started");
            }

            List<ClassBooking> bookings = await _classBookingRepository.GetAll();

            if (bookings.Any(b => b.MemberId == classBooking.MemberId && b.ClassId == classBooking.ClassId && b.Status == ClassBooking.BookingStatus.Booked))
            {
                return BadRequest("You have already booked this class");
            }

            bool spotReserved = await _classRepository.TryAddParticipant(classBooking.ClassId);

            if (!spotReserved)
            {
                return BadRequest("Class is fully booked");
            }

            ClassBooking createdBooking = await _classBookingRepository.Create(classBooking);

            _logger.LogInformation("Class booking created successfully for member with ID {MemberId}", classBooking.MemberId);

            return Ok(createdBooking);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating classbooking");
            return StatusCode(500);
        }
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Member,Admin")]
    public async Task<IActionResult> Update(int id, ClassBooking classBooking)
    {
        try
        {
            classBooking.Id = id;

            if (!int.TryParse(User.FindFirst("UserId")?.Value, out int memberId))
            {
                return Forbid();
            }

            ClassBooking? existingBooking = await _classBookingRepository.GetById(id);

            if (existingBooking == null)
            {
                return NotFound();
            }

            if (!User.IsInRole("Admin") && existingBooking.MemberId != memberId)
            {
                return Forbid();
            }

            // Protect the original member and class IDs
            classBooking.MemberId = existingBooking.MemberId;
            classBooking.ClassId = existingBooking.ClassId;

            // Only allow cancellation
            if (classBooking.Status != ClassBooking.BookingStatus.Cancelled)
            {
                return BadRequest("Only cancellation is allowed");
            }

            if (existingBooking.Status == ClassBooking.BookingStatus.Cancelled)
            {
                return BadRequest("Booking is already cancelled");
            }

            User? member = await _userServiceClient.GetUserAsync(classBooking.MemberId);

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

            Class? classItem = await _classRepository.GetById(classBooking.ClassId);

            if (classItem == null)
            {
                _logger.LogError("Cannot update booking. Class with ID {ClassId} does not exist", classBooking.ClassId);

                return NotFound("Class does not exist");
            }
            ClassBooking? updatedBooking = await _classBookingRepository.Update(id, classBooking);

            if (updatedBooking == null)
            {
                _logger.LogInformation("Class booking with ID {Id} was not found", id);
                return NotFound();
            }

            await _classRepository.RemoveParticipant(updatedBooking.ClassId);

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
    [Authorize(Roles = "Member,Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            if (!int.TryParse(User.FindFirst("UserId")?.Value, out int memberId))
            {
                return Forbid();
            }

            ClassBooking? existingBooking = await _classBookingRepository.GetById(id);

            if (existingBooking == null)
            {
                return NotFound();
            }

            if (!User.IsInRole("Admin") && existingBooking.MemberId != memberId)
            {
                return Forbid();
            }

            ClassBooking? deletedBooking = await _classBookingRepository.Delete(id);

            if (deletedBooking == null)
            {
                return NotFound();
            }

            if (deletedBooking.Status == ClassBooking.BookingStatus.Booked)
            {
                await _classRepository.RemoveParticipant(deletedBooking.ClassId);
            }

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting class booking with ID {Id}", id);
            return BadRequest();
        }
    }

    [HttpGet("class/{classId:int}/participants")]
    [Authorize(Roles = "Coach,Member,Admin")]
    public async Task<IActionResult> GetParticipants(int classId)
    {
        try
        {
            if (!int.TryParse(User.FindFirst("UserId")?.Value, out int userId))
            {
                return Forbid();
            }

            Class? classItem = await _classRepository.GetById(classId);

            if (classItem == null)
            {
                return NotFound("Class does not exist");
            }

            if (User.IsInRole("Coach") && classItem.CoachId != userId)
            {
                return Forbid();
            }

            List<ClassBooking> bookings = await _classBookingRepository.GetAll();

            List<ClassBooking> classBookings = bookings.Where(b => b.ClassId == classId).ToList();

            List<object> participants = new List<object>();

            foreach (ClassBooking booking in classBookings)
            {
                if (User.IsInRole("Member") && booking.Status != ClassBooking.BookingStatus.Booked)
                {
                    continue;
                }

                User? member = await _userServiceClient.GetUserAsync(booking.MemberId);

                if (member == null)
                {
                    continue;
                }

                if (User.IsInRole("Member"))
                {
                    participants.Add(new { Name = member.Name });
                }
                else
                {
                    participants.Add(new { Name = member.Name, Status = booking.Status.ToString() });
                }
            }

            return Ok(participants);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting participants for class {ClassId}", classId);

            return StatusCode(500);
        }
    }
}
