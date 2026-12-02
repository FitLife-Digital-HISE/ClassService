using Models;

namespace ClassService.Repositories;

public class InMemoryClassRepository : IClassRepository
{
    private readonly List<Class> _classes = new();

    public Task<Class> CreateAsync(Class newClass)
    {
        _classes.Add(newClass);

        return Task.FromResult(newClass);
    }
}