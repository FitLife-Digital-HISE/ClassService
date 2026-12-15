using Models;
using MongoDB.Driver;

namespace ClassService.Repositories;

public class ClassBookingRepository : IClassBookingRepository
{
    private readonly IMongoCollection<ClassBooking> _classBookings;
    private readonly ILogger<ClassBookingRepository> _logger;

    public ClassBookingRepository(
        IConfiguration configuration,
        ILogger<ClassBookingRepository> logger)
    {
        _logger = logger;

        MongoClient client = new MongoClient(
            configuration["MongoDb:ConnectionString"]);

        IMongoDatabase database = client.GetDatabase(
            configuration["MongoDb:DatabaseName"]);

        _classBookings = database.GetCollection<ClassBooking>("ClassBookings");
    }

    public async Task<ClassBooking?> GetById(int id)
    {
        try
        {
            return await _classBookings
                .Find(classBooking => classBooking.Id == id)
                .FirstOrDefaultAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting class booking with ID {Id}", id);
            throw;
        }
    }

    public async Task<List<ClassBooking>> GetAll()
    {
        try
        {
            return await _classBookings
                .Find(_ => true)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all class bookings");
            throw;
        }
    }
    private static int _nextId = 1;
    public async Task<ClassBooking> Create(ClassBooking classBooking)
    {
        try
        {
            classBooking.Id = _nextId++;
            await _classBookings.InsertOneAsync(classBooking);
            return classBooking;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating class booking");
            throw;
        }
    }

    public async Task<ClassBooking?> Update(int id, ClassBooking classBooking)
    {
        try
        {
            var filter = Builders<ClassBooking>.Filter.Eq(c => c.Id, id);
            ClassBooking? existingClassBooking = await _classBookings.Find(filter).FirstOrDefaultAsync();

            if (existingClassBooking == null)
            {
                return null;
            }

            existingClassBooking.Status = classBooking.Status;
            existingClassBooking.ClassId = classBooking.ClassId;
            existingClassBooking.MemberId = classBooking.MemberId;

            await _classBookings.ReplaceOneAsync(filter, existingClassBooking);
            return existingClassBooking;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating class booking with ID {Id}", id);
            throw;
        }
    }

    public async Task<ClassBooking?> Delete(int id)
    {
        try
        {
            return await _classBookings.FindOneAndDeleteAsync(
                classBooking => classBooking.Id == id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting class booking with ID {Id}", id);
            throw;
        }
    }

    public async Task DeleteByClassId(int classId)
    {
        try
        {
            await _classBookings.DeleteManyAsync(
                classBooking => classBooking.ClassId == classId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting bookings for class with ID {Id}", classId);
            throw;
        }
    }
}