using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Models;

public class Class
{
    public int Id { get; set; } 
    public string? Title { get; set; }
    public string? Description { get; set; }
    public int Capacity { get; set; }
    public int Participants { get; set; }
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
    public string? Category { get; set; }
    public string? Location { get; set; }
    public string? Studio {get; set;}
    
    public int CoachId { get; set; }
    public List<ClassBooking> ClassBookings { get; set; } = new();
}