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

builder.Services.ConfigureOpenApi();
builder.Services.AddControllers(
    config =>
    {
        config.RespectBrowserAcceptHeader = true;
        config.ReturnHttpNotAcceptable = true;

    }).AddNewtonsoftJson()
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

app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment() || app.Environment.EnvironmentName== "Docker")
{
    app.MapOpenApi("/openapi/{documentName}.json");
    //app.MapOpenApi("/openapi/doc1.json");

    app.MapScalarApiReference("/scalar/v1", options =>
    {
        options.WithTitle("BooksAPI with Scalar")
             .WithOpenApiRoutePattern("/openapi/v1.json");

        options.Theme = ScalarTheme.BluePlanet;
        options.HideModels = true;
        options.ShowSidebar = false;
        options.HideSearch = true;
        options.Layout = ScalarLayout.Classic;
    });
    app.MapScalarApiReference("/scalar/v2", options =>
    {
        options.WithTitle("BooksAPI with Scalar")
        .WithOpenApiRoutePattern("/openapi/v2.json");

        options.Theme = ScalarTheme.BluePlanet;
        options.HideModels = true;
        options.ShowSidebar = false;
        options.HideSearch = true;
        options.Layout = ScalarLayout.Classic;
    });
}
app.UseStaticFiles();
app.UseHttpsRedirection();
app.UseForwardedHeaders();// IpRateLimit’ten önce çalýþmalý
app.UseIpRateLimiting();
app.UseCors("CorsPolicy");
app.UseHttpCacheHeaders();

app.MapControllers();

app.Run();
