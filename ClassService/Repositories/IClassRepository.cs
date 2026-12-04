using Models;

namespace ClassService.Repositories;

public interface IClassRepository
{
    Task<Class> CreateAsync(Class newClass);
    Task<List<Class>> GetAllAsync();
    Task<Class?> GetByIdAsync(int id);
    Task<Class?> UpdateAsync(int id, Class updatedClass);
    Task<bool> DeleteAsync(int id);
}