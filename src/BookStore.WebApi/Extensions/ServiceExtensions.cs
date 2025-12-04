using Presentation.ActionFilters;

namespace BookStore.WebApi.Extensions
{
    public static class ServiceExtensions
    {
        public static void ConfigureActionFilter(this IServiceCollection services)
        {
            services.AddSingleton<LogFilterAttribute>();

        }
    }
}
