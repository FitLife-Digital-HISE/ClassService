using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;namespace Models;

public class ClassBooking
{
    public int Id { get; set; }
    
    [BsonRepresentation(BsonType.String)]
    public BookingStatus Status { get; set; } = BookingStatus.Booked;
    
    public int ClassId { get; set; }
    public int MemberId { get; set; }
    
}

public enum BookingStatus
{
    Booked,
    Cancelled,
}