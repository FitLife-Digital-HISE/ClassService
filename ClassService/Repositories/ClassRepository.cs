using Models;
using MongoDB.Driver;

namespace ClassService.Repositories;

public class ClassRepository
{
    private readonly IMongoCollection<Class> _classes;

    public ClassRepository(IMongoDatabase database)
    {
        _classes = database.GetCollection<Class>("Classes");
    }

    public async Task<Class> CreateAsync(Class newClass)
    {
        await _classes.InsertOneAsync(newClass);
        return newClass;
    }
}