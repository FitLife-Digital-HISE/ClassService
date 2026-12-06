using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;namespace Models;

public class ClassBooking
{
    public int Id { get; set; }
    
    [BsonRepresentation(BsonType.String)]
    public BookingStatus Status { get; set; } = BookingStatus.Booked;
    
    public int ClassId { get; set; }
    public int MemberId { get; set; }
    
    public ClassBooking(int id, BookingStatus status, int classId, int memberId)
    {
        Id = id;
        Status = status;
        ClassId = classId;
        MemberId = memberId;
    }
    
}

public enum BookingStatus
{
    Booked,
    Cancelled,
}