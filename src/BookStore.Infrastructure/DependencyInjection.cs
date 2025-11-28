using BookStore.Application.Common.Interfaces;
using BookStore.Infrastructure.Logging;
using Microsoft.Extensions.DependencyInjection;
using NLog;

namespace BookStore.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBookStoreInfrastructureServices(this IServiceCollection services)
        {
            LogManager.Setup().LoadConfigurationFromFile(string.Concat(Directory.GetCurrentDirectory(), "/nlog.config"));
            services.AddSingleton<IloggerService, LoggerManager>();

            return services;
        }
    }
}
