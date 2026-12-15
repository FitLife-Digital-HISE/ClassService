using Models;
using MongoDB.Driver;

namespace ClassService.Repositories;

public class ClassRepository : IClassRepository
{
    private readonly IMongoCollection<Class> _classes;
    private readonly ILogger<ClassRepository> _logger;

    public ClassRepository(
        IConfiguration configuration,
        ILogger<ClassRepository> logger)
    {
        _logger = logger;

        MongoClient client = new MongoClient(
            configuration["MongoDb:ConnectionString"]);

        IMongoDatabase database = client.GetDatabase(
            configuration["MongoDb:DatabaseName"]);

        _classes = database.GetCollection<Class>("Classes");
    }

    public async Task<Class?> GetById(int id)
    {
        try
        {
            return await _classes
                .Find(classItem => classItem.Id == id)
                .FirstOrDefaultAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting class with ID {Id}", id);
            throw;
        }
    }

    public async Task<List<Class>> GetAll()
    {
        try
        {
            return await _classes
                .Find(_ => true)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all classes");
            throw;
        }
    }
    private static int _nextId = 1;
    public async Task<Class> Create(Class classItem)
    {
        try
        {
            classItem.Id = _nextId++;
            await _classes.InsertOneAsync(classItem);
            return classItem;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating class");
            throw;
        }
    }

    public async Task<Class?> Update(int id, Class classItem)
    {
        try
        {
            var filter = Builders<Class>.Filter.Eq(c => c.Id, id);
            Class? existingClass = await _classes.Find(filter).FirstOrDefaultAsync();

            if (existingClass == null)
            {
                return null;
            }

            UpdateDefinition<Class> update = Builders<Class>.Update
                .Set(c => c.Title, classItem.Title)
                .Set(c => c.Description, classItem.Description)
                .Set(c => c.Capacity, classItem.Capacity)
                .Set(c => c.Start, classItem.Start)
                .Set(c => c.End, classItem.End)
                .Set(c => c.Category, classItem.Category)
                .Set(c => c.Location, classItem.Location)
                .Set(c => c.Studio, classItem.Studio)
                .Set(c => c.CoachId, classItem.CoachId);

            await _classes.UpdateOneAsync(filter, update);
            return await _classes.Find(filter).FirstOrDefaultAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating class with ID {Id}", id);
            throw;
        }
    }

    public async Task<bool> TryAddParticipant(int classId)
    {
        try
        {
            var filter = Builders<Class>.Filter.Where(c => c.Id == classId && c.Participants < c.Capacity);
            UpdateDefinition<Class> update = Builders<Class>.Update.Inc(c => c.Participants, 1);

            UpdateResult result = await _classes.UpdateOneAsync(filter, update);
            return result.ModifiedCount == 1;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding participant to class with ID {Id}", classId);
            throw;
        }
    }

    public async Task RemoveParticipant(int classId)
    {
        try
        {
            var filter = Builders<Class>.Filter.Where(c => c.Id == classId && c.Participants > 0);
            UpdateDefinition<Class> update = Builders<Class>.Update.Inc(c => c.Participants, -1);


            await _classes.UpdateOneAsync(filter, update);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing participant from class with ID {Id}", classId);
            throw;
        }
    }

    public async Task<Class?> Delete(int id)
    {
        try
        {
            return await _classes.FindOneAndDeleteAsync(
                classItem => classItem.Id == id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting class with ID {Id}", id);
            throw;
        }
    }
}
