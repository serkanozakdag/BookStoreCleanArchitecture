using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using MediatR;
using BookStore.Application.Interfaces;

namespace BookStore.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBookStoreApplication(this IServiceCollection services)
        {
            // Register application services here
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
            
            return services;
        }
    }
}
