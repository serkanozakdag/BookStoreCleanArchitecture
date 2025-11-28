using BookStore.Application;
using BookStore.Infrastructure;
using BookStore.Persistence;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddNewtonsoftJson();
builder.Services.AddOpenApi("api");

builder.Services.AddBookStoreApplication();
builder.Services.AddBookStorePersistence(builder.Configuration);
builder.Services.AddBookStoreInfrastructureServices();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.MapScalarApiReference(options =>
    {
        options.WithTitle("API with Scalar")
                .WithOpenApiRoutePattern("/openapi/api.json")
                .Theme = ScalarTheme.BluePlanet; ;

    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
