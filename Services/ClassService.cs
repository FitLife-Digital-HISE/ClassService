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
}