using MongoDB.Driver;
using Models;

namespace ClassService.Repositories;

public class ClassRepository : IClassRepository
{
    private IMongoCollection<Class> _collection;
    private readonly ILogger<ClassRepository> _logger;

    public ClassRepository(ILogger<ClassRepository> logger,IConfiguration config)
    {
        _logger = logger;
        string? connectionString = config["MongoDb:ConnectionString"];
        string? databaseName = config["MongoDb:DatabaseName"];

        _logger.LogInformation(
            "Connecting to database {DatabaseName}",
            databaseName
        );
        
        MongoClient mongoClient = new MongoClient(connectionString);
        IMongoDatabase mongoDatabase = mongoClient.GetDatabase(databaseName);

        _collection = mongoDatabase.GetCollection<Class>("Classes");
    }

    public async Task<Class?> GetById(int id)
    {
        var filter = Builders<Class>.Filter.Eq(c => c.Id, id);

        Class? classItem = await _collection.Find(filter).FirstOrDefaultAsync();

        return classItem;
    }

    public async Task<List<Class>> GetAll()
    {
        var filter = Builders<Class>.Filter.Empty;

        List<Class> classes = await _collection.Find(filter).ToListAsync();

        return classes;
    }

    public async Task<Class> Create(Class classItem)
    {
        await _collection.InsertOneAsync(classItem);

        return classItem;
    }

    public async Task<Class?> Update(int id, Class classItem)
    {
        var filter = Builders<Class>.Filter.Eq(c => c.Id, id);

        Class? existingClass = await _collection.Find(filter).FirstOrDefaultAsync();

        if (existingClass == null)
            return null;

        // Update properties
        // Add your Class properties here

        await _collection.ReplaceOneAsync(filter, classItem);

        return classItem;
    }

    public async Task<Class?> Delete(int id)
    {
        var filter = Builders<Class>.Filter.Eq(c => c.Id, id);

        Class? classItem = await _collection.FindOneAndDeleteAsync(filter);

        return classItem;
    }
}