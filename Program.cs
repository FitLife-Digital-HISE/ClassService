using Clients;
using Scalar.AspNetCore;
    
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddHttpClient<UserServiceClient>(client =>
{
// PORT-nr. herunder skal tilpasses jeres eget UserService (se launchSettings
    client.BaseAddress = new Uri("https://localhost:5003/");
});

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
