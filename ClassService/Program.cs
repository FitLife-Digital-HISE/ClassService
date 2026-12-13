using System.Text;
using System.Text.Json.Serialization;
using Clients;
using ClassService.Repositories;
using NLog;
using NLog.Web;
using Scalar.AspNetCore;
using ClassService.Messaging;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using VaultSharp;
using VaultSharp.V1.AuthMethods;
using VaultSharp.V1.AuthMethods.UserPass;

var logger = NLog.LogManager.Setup().LoadConfigurationFromAppSettings().GetCurrentClassLogger();
logger.Info("start ClassService");

try
{
    DotNetEnv.Env.Load();
    var builder = WebApplication.CreateBuilder(args);

    string vaultAddress = Environment.GetEnvironmentVariable("VAULT_ADDRESS")!;
    string vaultUsername = Environment.GetEnvironmentVariable("VAULT_USERNAME")!;
    string vaultPassword = Environment.GetEnvironmentVariable("VAULT_PASSWORD")!;

    IAuthMethodInfo authMethod = new UserPassAuthMethodInfo(vaultUsername, vaultPassword);
    var vaultClientSettings = new VaultClientSettings(vaultAddress, authMethod)
    {
        Namespace = null,
    };
    IVaultClient vaultClient = new VaultClient(vaultClientSettings);
    var vaultSecret = await vaultClient.V1.Secrets.KeyValue.V2.ReadSecretAsync("fitlife", mountPoint: "secret");
    
//from vault
    string mySecret = vaultSecret.Data.Data["Secret"].ToString()!;
    string myIssuer = vaultSecret.Data.Data["Issuer"].ToString()!;
    
// to application
    builder.Configuration["Secret"] = mySecret;
    builder.Configuration["Issuer"] = myIssuer;
    
    // Get MongoDB connection string from Vault
    var mongoSecret = await vaultClient.V1.Secrets.KeyValue.V2
        .ReadSecretAsync("mongodb", mountPoint: "secret");

    string mongoConnectionString =
        mongoSecret.Data.Data["ConnectionString"].ToString()!;

    builder.Configuration["MongoDb:ConnectionString"] = mongoConnectionString;
    
    //Get RabbitMQ secret from vault
    var rabbitSecret = await vaultClient.V1.Secrets.KeyValue.V2
        .ReadSecretAsync("rabbitmq", mountPoint: "secret");

    string rabbitUsername =
        rabbitSecret.Data.Data["Username"].ToString()!;

    string rabbitPassword =
        rabbitSecret.Data.Data["Password"].ToString()!;

    builder.Configuration["RabbitMQ:UserName"] = rabbitUsername;
    builder.Configuration["RabbitMQ:Password"] = rabbitPassword;
    // Add services to the container.

    builder.Services.AddControllers()
        .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter());
    });
    builder.Services.AddScoped<IClassRepository, ClassRepository>();
    builder.Services.AddScoped<IClassBookingRepository, ClassBookingRepository>();


    builder.Services
        .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters()
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = myIssuer,
                ValidAudience = "http://localhost",
                IssuerSigningKey =
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(mySecret))
            };
        });
    
    builder.Services.AddOpenApi();
    builder.Services.AddHttpContextAccessor();
    builder.Services.AddTransient<AuthForwardingHandler>();

    builder.Services.AddHttpClient<IUserServiceClient, UserServiceClient>(client =>
    {
        client.BaseAddress = new Uri(builder.Configuration["UserService:BaseUrl"]!);
    }).AddHttpMessageHandler<AuthForwardingHandler>();

    

    builder.Logging.ClearProviders();
    builder.Logging.AddConsole();
    builder.Host.UseNLog();

    builder.Services.AddSingleton<RabbitMqConnection>();
    builder.Services.AddHostedService<RabbitMqConsumer>();
    
    var app = builder.Build();

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        // 1. Lav OpenAPI endepunkt (defaults to /openapi/v1.json)
        app.MapOpenApi();
        // 2. Start Scalar webUI (default: /scalar/v1)
        app.MapScalarApiReference();
    }

    //app.UseHttpsRedirection();    

    app.UseAuthentication();
    app.UseAuthorization();

    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    logger.Error(ex, "Stopped program because of exception");
    throw;
}
finally
{
    NLog.LogManager.Shutdown();
}
