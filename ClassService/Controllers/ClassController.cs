using Microsoft.AspNetCore.Mvc;
using Models;
using ClassService.Repositories;

namespace ClassService.Controllers;

[ApiController]
[Route("[controller]")]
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
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Class>> GetById(int id)
    {
        try
        {
            var classItem = await _classRepository.GetById(id);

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
    public async Task<ActionResult<List<Class>>> GetAll()
    {
        try
        {
            var classes = await _classRepository.GetAll();
            return Ok(classes);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all classes");
            return BadRequest();
        }
    }

    [HttpPost]
    public async Task<ActionResult<Class>> Create(Class classItem)
    {
        try
        {
            var createdClass = await _classRepository.Create(classItem);
            return Ok(createdClass);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating class");
            return StatusCode(500);
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Class classItem)
    {
        if (id != classItem.Id)
        {
            return BadRequest("ID does not match");
        }

        try
        {
            var updatedClass = await _classRepository.Update(id, classItem);

            if (updatedClass == null)
            {
                return NotFound();
            }

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating class with ID {Id}", id);
            return BadRequest();
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var deletedClass = await _classRepository.Delete(id);

            if (deletedClass == null)
            {
                return NotFound();
            }

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting class with ID {Id}", id);
            return BadRequest();
        }
    }
}