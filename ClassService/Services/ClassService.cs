using Models;
using ClassService.Repositories;

namespace ClassService.Services;

public class ClassService
{
    private readonly IClassRepository _repository;

    public ClassService(IClassRepository repository)
    {
        _repository = repository;
    }

    //validation added
    public async Task<Class> CreateClassAsync(Class newClass)
    {
        if (string.IsNullOrWhiteSpace(newClass.Title))
        {
            throw new ArgumentException("Title is required.");
        }

        if (newClass.Capacity <= 0)
        {
            throw new ArgumentException("Capacity must be greater than zero.");
        }

        if (newClass.End <= newClass.Start)
        {
            throw new ArgumentException("End time must be after start time.");
        }

        newClass.Participants = 0;
        newClass.ClassBookings = new();

        return await _repository.CreateAsync(newClass);
    }
    
    public async Task<List<Class>> GetAllClassesAsync()
    {
        return await _repository.GetAllAsync();
    }
    
    public async Task<Class?> GetClassByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }
    
    public async Task<Class?> UpdateClassAsync(int id, Class updatedClass)
    {
        var existingClass = await _repository.GetByIdAsync(id);

        if (existingClass == null)
        {
            return null;
        }

        if (string.IsNullOrWhiteSpace(updatedClass.Title))
        {
            throw new ArgumentException("Title is required.");
        }

        if (updatedClass.Capacity <= 0)
        {
            throw new ArgumentException("Capacity must be greater than zero.");
        }

        if (updatedClass.Capacity < existingClass.Participants)
        {
            throw new ArgumentException("Capacity cannot be less than the number of participants.");
        }

        if (updatedClass.End <= updatedClass.Start)
        {
            throw new ArgumentException("End time must be after start time.");
        }

        return await _repository.UpdateAsync(id, updatedClass);
    }
    
    public async Task<bool> DeleteClassAsync(int id)
    {
        var existingClass = await _repository.GetByIdAsync(id);

        if (existingClass == null)
        {
            return false;
        }

        if (existingClass.Participants > 0)
        {
            throw new InvalidOperationException(
                "Cannot delete a class with registered participants.");
        }

        return await _repository.DeleteAsync(id);
    }
}