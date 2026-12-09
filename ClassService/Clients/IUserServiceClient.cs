using Models;

namespace Clients;

public interface IUserServiceClient
{
    Task<User?> GetUserAsync(int userId);
}