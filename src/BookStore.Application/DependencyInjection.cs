using System.Reflection;
using BookStore.Application.Common.Validators;
using BookStore.Application.DataTransferObjects;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.DependencyInjection;

namespace BookStore.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBookStoreApplication(this IServiceCollection services)
        {
            // Register application services here
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
            services.AddAutoMapper(typeof(BookProfile));

            services.AddFluentValidationAutoValidation()
                  .AddFluentValidationClientsideAdapters();
            
            services.AddTransient<IValidator<BookDtoForInsertion>, BookValidationForInsertion>();
            services.AddTransient<IValidator<BookDtoForUpdate>, BookValidationForUpdate>();
            return services;
        }
    }
}
