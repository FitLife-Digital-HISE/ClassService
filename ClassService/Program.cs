using System.Text.Json.Serialization;
using Clients;
using ClassService.Repositories;
using NLog;
//using MongoDB.Driver;
using NLog.Web;
using Scalar.AspNetCore;
using ClassService.Messaging;

var logger = NLog.LogManager.Setup().LoadConfigurationFromAppSettings().GetCurrentClassLogger();
logger.Debug("start ClassService");

try
{
    var builder = WebApplication.CreateBuilder(args);

    // Add services to the container.

    builder.Services.AddControllers()
        .AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.Converters.Add(
                new JsonStringEnumConverter()
            );
        });
    builder.Services.AddScoped<IClassRepository, ClassRepository>();
    builder.Services.AddScoped<IClassBookingRepository, ClassBookingRepository>();

    builder.Services.AddOpenApi();

    builder.Services.AddHttpClient<UserServiceClient>(client =>
    {
        // PORT-nr.tilpasses til UserService
        client.BaseAddress = new Uri("https://localhost:5003/");
    });

    // Configure MongoDB (temporarily disabled)
    /*
    builder.Services.AddSingleton<IMongoDatabase>(sp =>
    {
        var client = new MongoClient(
            builder.Configuration["MongoDb:ConnectionString"]);

        return client.GetDatabase(
            builder.Configuration["MongoDb:DatabaseName"]);
    });
    */

    builder.Logging.ClearProviders();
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

    app.UseHttpsRedirection();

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