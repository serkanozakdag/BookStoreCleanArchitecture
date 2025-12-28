using System.Reflection;
using BookStore.Application.Common.Interfaces;
using BookStore.Application.Common.Services;
using BookStore.Application.Common.Validators;
using BookStore.Application.Features.Authentication.Commands.Login;
using BookStore.Application.Features.Authentication.Commands.Register;
using BookStore.Application.Features.Books.Commands;
using FluentValidation;
using MediatR;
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
            services.AddScoped<IBookLookupService, BookLookupManager>();
            services.AddScoped<ICategoryLookupService, CategoryLookupManager>();

            //services.AddFluentValidationAutoValidation().AddFluentValidationClientsideAdapters();

            //services.AddTransient<IValidator<CreateBookCommand>, BookValidationForInsertion>();
            //services.AddTransient<IValidator<UpdateBookCommand>, BookValidationForUpdate>();
            //services.AddTransient<IValidator<UpdatePatchBookCommand>, BookValidationForPatchUpdate>();


            // Abstract Validator ve Abstract Command class'larından  türeyenleri teker teker IoC'ye kaydetmek yerine,buşekilde topluca kaydediyoruz. 
            // Bu sayede yeni eklenen validator'lar için ayrıca IoC kaydı yapmaya gerek kalmıyor.
            services.AddValidatorsFromAssemblyContaining<BaseBookValidator<BooksCommand>>();
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
            
            services.AddTransient<IValidator<RegisterCommand>, AuthValidation>();
            services.AddTransient<IValidator<LoginCommand>, AuthValidation>();
            //RefreshCommand validation için Ioc Kaydına gerek yok. AddValidatorsFromAssemblyContaining metodu işi hallediyor. 
            //AuthValidation abstract olduğu için RegisterCommand ve LoginCommand'ın açıkça belirtilmesi gerekir.


            return services;
        }
    }
}
