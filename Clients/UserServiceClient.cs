namespace Clients;
using Models;
 public class UserServiceClient
 {
     private readonly HttpClient _httpClient;
     public UserServiceClient(HttpClient httpClient)
     {
         _httpClient = httpClient;
     }
     public async Task<User?> GetUserAsync(Guid userId)
     {
         var response = await _httpClient.GetAsync($"api/user/{userId}");
         if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
         {
             return null;
         }
         response.EnsureSuccessStatusCode();
         return await response.Content.ReadFromJsonAsync<User>();
     }
 }