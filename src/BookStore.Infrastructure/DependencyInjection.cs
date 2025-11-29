using BookStore.Application.Common.Interfaces;
using BookStore.Infrastructure.Logging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NLog;
using NLog.Config;
using NLog.Targets;


namespace BookStore.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBookStoreInfrastructureServices(this IServiceCollection services , IConfiguration configuration)
        {
            // NLog yükle
            LogManager.Setup()
                .LoadConfigurationFromFile(string.Concat(Directory.GetCurrentDirectory(), "/nlog.config"));
            var config = LogManager.Configuration;
            var logsDbConnString = configuration.GetConnectionString("DefaultConnection");
            var dbtarget = config.FindTargetByName<DatabaseTarget>("db");
            
            if (dbtarget is null)
                throw new InvalidOperationException("NLog hedefi 'db' bulunamadı. nlog.config içindeki <target name=\"db\" ...> kontrol et.");            
            
            dbtarget.ConnectionString = logsDbConnString;
           
            LogManager.Configuration = config;
            
            services.AddSingleton<IloggerService, LoggerManager>();

            return services;
        }
    }
}
