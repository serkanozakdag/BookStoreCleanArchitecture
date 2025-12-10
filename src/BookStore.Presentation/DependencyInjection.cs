using BookStore.Application.DataTransferObjects;
using BookStore.Presentation.Services.DataShaping;
using Microsoft.Extensions.DependencyInjection;

namespace BookStore.Presentation
{
    public static class DependencyInjection
    {

        public static IServiceCollection AddBookStorePresentation(this IServiceCollection services)
        {
            services.AddScoped<IDataShaper<BookDto>, DataShaper<BookDto>>();

            return services;
        }
    }
}
