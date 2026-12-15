using Models;

namespace ClassService.Repositories;

public interface IClassRepository
{
    Task<Class?> GetById(int id);
    Task<List<Class>> GetAll();
    Task<Class> Create(Class classItem);
    Task<Class?> Update(int id, Class classItem);
    Task<bool> TryAddParticipant(int classId);
    Task RemoveParticipant(int classId);
    Task<Class?> Delete(int id);

}
