using Models;

namespace ClassService.Repositories;

public interface IClassRepository
{
    Task<Class> CreateAsync(Class newClass);
    Task<List<Class>> GetAllAsync();
}