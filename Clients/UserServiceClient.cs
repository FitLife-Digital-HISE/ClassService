namespace Clients;
public class UserServiceClient
{
    private readonly HttpClient _httpClient;
    public UserServiceClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }
    public async Task<Models.User?> GetUserAsync(Guid customerId)
    {
        var response = await _httpClient.GetAsync($"user/{customerId}");
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Models.User>();
    }
}