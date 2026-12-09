using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
namespace Models;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Telephone { get; set; }
    public string PasswordHash { get; set; }
    
    [BsonRepresentation(BsonType.String)]
    public Roles Role { get; set; }
    
    public enum Roles
    {
        Coach,
        Member
    }
    public User(int id, string name, string email, string telephone, string passwordHash, Roles role)
    {
        Id = id;
        Name = name;
        Email = email;
        Telephone = telephone;
        PasswordHash = passwordHash;
        Role = role;
    }
}