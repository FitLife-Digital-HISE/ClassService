using MongoDB.Driver;
using Models;

namespace ClassService.Repositories;

public class ClassBookingRepository : IClassBookingRepository
{
    private IMongoCollection<ClassBooking> _collection;
    private readonly ILogger<ClassRepository> _logger;

    public ClassBookingRepository(ILogger<ClassRepository> logger,IConfiguration config)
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

        _collection = mongoDatabase.GetCollection<ClassBooking>("ClassBookings");
    }

    public async Task<ClassBooking?> GetById(int id)
    {
        var filter = Builders<ClassBooking>.Filter.Eq(c => c.Id, id);

        ClassBooking? classBooking = await _collection.Find(filter).FirstOrDefaultAsync();

        return classBooking;
    }

    public async Task<List<ClassBooking>> GetAll()
    {
        var filter = Builders<ClassBooking>.Filter.Empty;

        List<ClassBooking> classBookings = await _collection.Find(filter).ToListAsync();

        return classBookings;
    }

    public async Task<ClassBooking> Create(ClassBooking classBooking)
    {
        await _collection.InsertOneAsync(classBooking);

        return classBooking;
    }

    public async Task<ClassBooking?> Update(int id, ClassBooking classBooking)
    {
        var filter = Builders<ClassBooking>.Filter.Eq(c => c.Id, id);

        ClassBooking? existingClassBooking = await _collection.Find(filter).FirstOrDefaultAsync();

        if (existingClassBooking == null)
            return null;

        existingClassBooking.Status = classBooking.Status;
        existingClassBooking.ClassId = classBooking.ClassId;
        existingClassBooking.MemberId = classBooking.MemberId;

        await _collection.ReplaceOneAsync(filter, existingClassBooking);

        return existingClassBooking;
    }

    public async Task<ClassBooking?> Delete(int id)
    {
        var filter = Builders<ClassBooking>.Filter.Eq(c => c.Id, id);

        ClassBooking? classBooking = await _collection.FindOneAndDeleteAsync(filter);

        return classBooking;
    }
}