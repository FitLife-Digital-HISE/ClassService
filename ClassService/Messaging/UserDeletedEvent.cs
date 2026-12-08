using System.Text.Json;

namespace ClassService.Messaging;

public class UserDeletedEvent
{
    public int UserId { get; set; }
}