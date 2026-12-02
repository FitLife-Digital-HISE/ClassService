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

    public async Task<Class> CreateClassAsync(Class newClass)
    {
        newClass.Participants = 0;
        newClass.ClassBookings = new();

        return await _repository.CreateAsync(newClass);
    }
}