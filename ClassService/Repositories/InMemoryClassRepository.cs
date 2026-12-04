using Models;

namespace ClassService.Repositories;

public class InMemoryClassRepository : IClassRepository
{
    private readonly List<Class> _classes = new()
    {
        new Class
        {
            Id = 1,
            Title = "Pilates",
            Description = "Pilates for beginners",
            Capacity = 20,
            Participants = 0,
            Start = new DateTime(2026, 12, 10, 10, 0, 0),
            End = new DateTime(2026, 12, 10, 11, 0, 0),
            Category = "Fitness",
            Location = "FitLife Aarhus",
            Studio = "Studio 1",
            CoachId = 1
        },
        new Class
        {
            Id = 2,
            Title = "Yoga",
            Description = "Yoga for all levels",
            Capacity = 15,
            Participants = 0,
            Start = new DateTime(2026, 12, 10, 12, 0, 0),
            End = new DateTime(2026, 12, 10, 13, 0, 0),
            Category = "Yoga",
            Location = "FitLife Aarhus",
            Studio = "Studio 2",
            CoachId = 2
        }
    };
    
    private int _nextId = 2;

    public Task<Class> CreateAsync(Class newClass)
    {
        lock (_classes)
        {
            newClass.Id = ++_nextId;
            _classes.Add(newClass);
        }

        return Task.FromResult(newClass);
    }
    
    public Task<List<Class>> GetAllAsync()
    {
        lock (_classes)
        {
            return Task.FromResult(_classes.ToList());
        }
    }
    
    public Task<Class?> GetByIdAsync(int id)
    {
        lock (_classes)
        {
            var existingClass = _classes.FirstOrDefault(c => c.Id == id);

            return Task.FromResult(existingClass);
        }
    }
    
    public Task<Class?> UpdateAsync(int id, Class updatedClass)
    {
        lock (_classes)
        {
            var existingClass = _classes.FirstOrDefault(c => c.Id == id);

            if (existingClass == null)
            {
                return Task.FromResult<Class?>(null);
            }

            existingClass.Title = updatedClass.Title;
            existingClass.Description = updatedClass.Description;
            existingClass.Capacity = updatedClass.Capacity;
            existingClass.Start = updatedClass.Start;
            existingClass.End = updatedClass.End;
            existingClass.Category = updatedClass.Category;
            existingClass.Location = updatedClass.Location;
            existingClass.Studio = updatedClass.Studio;

            return Task.FromResult<Class?>(existingClass);
        }
    }
    
    public Task<bool> DeleteAsync(int id)
    {
        lock (_classes)
        {
            var existingClass = _classes.FirstOrDefault(c => c.Id == id);

            if (existingClass == null)
            {
                return Task.FromResult(false);
            }

            _classes.Remove(existingClass);

            return Task.FromResult(true);
        }
    }
}