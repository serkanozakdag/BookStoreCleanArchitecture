using BookStore.Application.Common.Interfaces.EfCore;
using BookStore.Persistence.Authentication;
using BookStore.Persistence.EF;
using BookStore.Persistence.Mappings;
using BookStore.Persistence.Models;
using BookStore.Persistence.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace BookStore.Persistence
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBookStorePersistence(this IServiceCollection services, IConfiguration configuration)
        {
            //Identity
            services.AddAuthentication();
            services.AddDbContext<IdentityContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"), configure =>
                {
                    configure.MigrationsAssembly("BookStore.WebApi");
                });
            });
            services.AddIdentity<User, IdentityRole>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;

                options.Password.RequiredLength = 6;
                options.User.RequireUniqueEmail = true;

            })
           .AddEntityFrameworkStores<IdentityContext>()
           .AddDefaultTokenProviders();

            //Repository
            services.AddDbContext<RepositoryContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"), configure =>
                {
                    configure.MigrationsAssembly("BookStore.WebApi");
                });
            });
            services.AddScoped<IRepositoryManager, RepositoryManager>();

            //Services
            services.AddScoped<IBookRepository, BookRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IAuthService, AuthManager>();
            services.AddAutoMapper(typeof(AuthProfile));
            return services;
        }
    }
}
