using System.Text.Json;
using System.Text.Json.Serialization;
using Json.Schema;
namespace Clients;
public class UserServiceClient : IUserServiceClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<UserServiceClient> _logger;
    private static readonly JsonSchema _userSchema = LoadUserSchema();
    public UserServiceClient(HttpClient httpClient,ILogger<UserServiceClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }
    
    private static JsonSchema LoadUserSchema()
    {
        var schemaPath = Path.Combine(
            AppContext.BaseDirectory,
            "Schemas",
            "user.schema.json");

        var schemaJson = File.ReadAllText(schemaPath);

        using var schemaDocument = JsonDocument.Parse(schemaJson);

        return JsonSchema.Build(
            schemaDocument.RootElement.Clone(),
            new BuildOptions
            {
                Dialect = Dialect.Draft07
            });
    }
    public async Task<Models.User?> GetUserAsync(int userId)
    {
        try
        {
            _logger.LogInformation(
                "Getting user with ID {UserId} from UserService",
                userId);

            var response = await _httpClient.GetAsync($"user/{userId}");
            
            _logger.LogInformation(
                "UserService request: {Url}, Status: {StatusCode}",
                response.RequestMessage?.RequestUri,
                response.StatusCode);
            
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                _logger.LogInformation(
                    "User with ID {UserId} was not found",
                    userId);

                return null;
            }

            response.EnsureSuccessStatusCode();
            
            var json = await response.Content.ReadAsStringAsync();

            using var jsonDocument = JsonDocument.Parse(json);

            // Validate JSON against user schema
            var validationResult = _userSchema.Evaluate(
                jsonDocument.RootElement,
                new EvaluationOptions
                {
                    RequireFormatValidation = true
                });

            if (!validationResult.IsValid)
            {
                throw new InvalidDataException(
                    "UserService response does not match user.schema.json");
            }
            
            var user = JsonSerializer.Deserialize<Models.User>(
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    Converters = { new JsonStringEnumConverter()}
                });

            _logger.LogInformation(
                "Successfully retrieved and validated user with ID {UserId}",
                userId);

            return user;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error retrieving user with ID {UserId} from UserService",
                userId);

            throw;
        }
    }
}