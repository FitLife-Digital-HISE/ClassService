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
    [Authorize(Roles = "Member,Admin")]
    public async Task<ActionResult<ClassBooking>> GetById(int id)
    {
        try
        {
            if (!int.TryParse(User.FindFirst("UserId")?.Value, out var memberId))
            {
                return Forbid();
            }
            
            var classBooking = await _classBookingRepository.GetById(id);

            if (classBooking == null)
            {
                return NotFound();
            }
            
            if (!User.IsInRole("Admin") && classBooking.MemberId != memberId)
            {
                return Forbid();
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
    [Authorize(Roles = "Member,Admin")]
    public async Task<ActionResult<List<ClassBooking>>> GetAll()
    {
        try
        {
            if (!int.TryParse(User.FindFirst("UserId")?.Value, out var memberId))
            {
                return Forbid();
            }
            
            var classBookings = await _classBookingRepository.GetAll();

            var memberBookings = User.IsInRole("Admin")
                ? classBookings
                : classBookings.Where(b => b.MemberId == memberId).ToList();

            return Ok(memberBookings);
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
            if (!int.TryParse(User.FindFirst("UserId")?.Value, out var memberId))
            {
                return Forbid();
            }

            if (!User.IsInRole("Admin"))
            {
                classBooking.MemberId = memberId;
            }
            classBooking.Status = ClassBooking.BookingStatus.Booked;
            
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
            
            var bookings = await _classBookingRepository.GetAll();

            if (bookings.Any(b =>
                    b.MemberId == classBooking.MemberId &&
                    b.ClassId == classBooking.ClassId &&
                    b.Status == ClassBooking.BookingStatus.Booked))
            {
                return BadRequest("You have already booked this class");
            }
            
            var participantCount = bookings.Count(b =>
                b.ClassId == classBooking.ClassId &&
                b.Status == ClassBooking.BookingStatus.Booked);

            if (participantCount >= classItem.Capacity)
            {
                return BadRequest("Class is fully booked");
            }
            
            var createdBooking = await _classBookingRepository.Create(classBooking);
            await RefreshParticipantsAsync(createdBooking.ClassId);
            
            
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
    [Authorize(Roles = "Member,Admin")]
    public async Task<IActionResult> Update(int id, ClassBooking classBooking)
    {
        try
        {
            classBooking.Id = id;

            if (!int.TryParse(User.FindFirst("UserId")?.Value, out var memberId))
            {
                return Forbid();
            }

            var existingBooking = await _classBookingRepository.GetById(id);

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
            
            await RefreshParticipantsAsync(updatedBooking.ClassId);
            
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
            if (!int.TryParse(User.FindFirst("UserId")?.Value, out var memberId))
            {
                return Forbid();
            }

            var existingBooking = await _classBookingRepository.GetById(id);

            if (existingBooking == null)
            {
                return NotFound();
            }

            if (!User.IsInRole("Admin") && existingBooking.MemberId != memberId)
            {
                return Forbid();
            }
            
            var deletedBooking = await _classBookingRepository.Delete(id);

            if (deletedBooking == null)
            {
                return NotFound();
            }
            
            await RefreshParticipantsAsync(deletedBooking.ClassId);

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
            if (!int.TryParse(User.FindFirst("UserId")?.Value, out var userId))
            {
                return Forbid();
            }

            var classItem = await _classRepository.GetById(classId);

            if (classItem == null)
            {
                return NotFound("Class does not exist");
            }

            if (User.IsInRole("Coach") && classItem.CoachId != userId)
            {
                return Forbid();
            }

            var bookings = await _classBookingRepository.GetAll();

            var classBookings = bookings
                .Where(b => b.ClassId == classId)
                .ToList();

            var participants = new List<object>();

            foreach (var booking in classBookings)
            {
                if (User.IsInRole("Member") &&
                    booking.Status.ToString() != "Booked")
                {
                    continue;
                }

                var member = await _userServiceClient
                    .GetUserAsync(booking.MemberId);

                if (member == null)
                {
                    continue;
                }

                if (User.IsInRole("Member"))
                {
                    participants.Add(new
                    {
                        Name = member.Name
                    });
                }
                else
                {
                    participants.Add(new
                    {
                        Name = member.Name,
                        Status = booking.Status.ToString()
                    });
                }
            }

            return Ok(participants);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error getting participants for class {ClassId}",
                classId);

            return StatusCode(500);
        }
    }
    
    // Synchronizes the participant count with the active bookings.
    private async Task RefreshParticipantsAsync(int classId)
    {
        var bookings = await _classBookingRepository.GetAll();

        var participantCount = bookings.Count(b =>
            b.ClassId == classId &&
            b.Status == ClassBooking.BookingStatus.Booked);

        await _classRepository.UpdateParticipants(classId, participantCount);
    }
}