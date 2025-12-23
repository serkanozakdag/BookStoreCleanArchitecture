using AspNetCoreRateLimit;
using BookStore.Application;
using BookStore.Application.Common.Interfaces;
using BookStore.Infrastructure;
using BookStore.Persistence;
using BookStore.Presentation;
using BookStore.Presentation.Controllers;
using BookStore.WebApi.Extensions;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi("api");

builder.Services.AddControllers(
    config =>
    {
        config.RespectBrowserAcceptHeader = true;
        config.ReturnHttpNotAcceptable = true;

    })//.AddNewtonsoftJson()
    .AddXmlDataContractSerializerFormatters()
    .AddCustomCsvFormatter()
    .AddApplicationPart(typeof(BooksController).Assembly);

builder.Services.ConfigureCors();

builder.Services.AddBookStoreApplication();
builder.Services.AddBookStorePersistence(builder.Configuration);
builder.Services.AddBookStoreInfrastructure(builder.Configuration);
builder.Services.AddBookStorePresentation();

builder.Services.ConfigureActionFilter();
builder.Services.ConfigureRateLimitingOptions(builder.Configuration);
builder.Services.ConfigureJWT(builder.Configuration);

var app = builder.Build();

var logger = app.Services.GetRequiredService<IloggerService>();

app.ConfigureExceptionHandler(logger);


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
app.UseForwardedHeaders();// IpRateLimit’ten önce çalýþmalý
app.UseIpRateLimiting();
app.UseCors("CorsPolicy");
app.UseHttpCacheHeaders();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
