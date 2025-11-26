using System.Reflection;
using BookStore.Application.Interfaces;
using BookStore.Persistence.EF;
using BookStore.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace BookStore.Persistence
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBookStorePersistence(this IServiceCollection services, IConfiguration configuration)
        {

            services.AddDbContext<RepositoryContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"), configure =>
                {   
                    configure.MigrationsAssembly("BookStore.WebApi");
                });
            });

            services.AddScoped<IRepositoryManager, RepositoryManager>();


            // Register persistence services here
            // e.g., DbContext, Repositories, etc.
            return services;
        }
    }
}
