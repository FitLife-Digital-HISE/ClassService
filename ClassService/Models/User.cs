using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
namespace Models;

public class User
{
    [BsonRepresentation(BsonType.String)]
    public User Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public int Telephone { get; set; }
    public Roles Role { get; set; }
    
    public enum Roles
    {
        Coach,
        Member
    }
}

