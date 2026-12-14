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

        var client = new MongoClient(
            configuration["MongoDb:ConnectionString"]);

        var database = client.GetDatabase(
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

            existingClass.Title = classItem.Title;
            existingClass.Description = classItem.Description;
            existingClass.Capacity = classItem.Capacity;
            existingClass.Participants = classItem.Participants;
            existingClass.Start = classItem.Start;
            existingClass.End = classItem.End;
            existingClass.Category = classItem.Category;
            existingClass.Location = classItem.Location;
            existingClass.Studio = classItem.Studio;
            existingClass.CoachId = classItem.CoachId;

            await _classes.ReplaceOneAsync(filter, existingClass);
            return existingClass;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating class with ID {Id}", id);
            throw;
        }
    }
    
    // Updates only the participant count without overwriting other class properties.
    public async Task UpdateParticipants(int classId, int participants)
    {
        try
        {
            var filter = Builders<Class>.Filter.Eq(c => c.Id, classId);

            var update = Builders<Class>.Update.Set(c => c.Participants, participants);

            await _classes.UpdateOneAsync(filter, update);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating participants for class with ID {Id}", classId);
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