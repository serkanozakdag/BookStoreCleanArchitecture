using Presentation.ActionFilters;

namespace BookStore.WebApi.Extensions
{
    public static class ServiceExtensions
    {
        public static void ConfigureActionFilter(this IServiceCollection services)
        {
            services.AddSingleton<LogFilterAttribute>();

        }

        public static void ConfigureCors(this IServiceCollection services)
        {
            services.AddCors(options =>
            {
                options.AddPolicy("CorsPolicy", builder =>
                    builder.AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader()
                    .WithExposedHeaders("X-Pagination")
                );
            });
        }
    }
}
