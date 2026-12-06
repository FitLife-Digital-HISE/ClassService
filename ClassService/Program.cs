using Clients;
using Scalar.AspNetCore;
//using MongoDB.Driver;
using ClassService.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Configure UserServiceClient
builder.Services.AddHttpClient<UserServiceClient>(client =>
{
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

// Register repositories
builder.Services.AddScoped<IClassRepository, ClassRepository>();
builder.Services.AddScoped<IClassBookingRepository, ClassBookingRepository>();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();