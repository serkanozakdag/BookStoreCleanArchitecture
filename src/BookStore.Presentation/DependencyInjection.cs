using Asp.Versioning;
using Asp.Versioning.Conventions;
using BookStore.Application.DataTransferObjects;
using BookStore.Presentation.Controllers;
using BookStore.Presentation.Services.DataShaping;
using BookStore.Presentation.Services.Hateoas;
using Marvin.Cache.Headers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.Extensions.DependencyInjection;

namespace BookStore.Presentation
{
    public static class DependencyInjection
    {

        public static IServiceCollection AddBookStorePresentation(this IServiceCollection services)
        {
            services.AddHttpContextAccessor();
            services.AddScoped<IDataShaper<BookDto>, DataShaper<BookDto>>();
            services.AddScoped<IBookLinks, BookLinks>();
            services.AddHttpCacheHeaders(expirationOptions =>
            {
                expirationOptions.MaxAge = 15;
                expirationOptions.CacheLocation = CacheLocation.Public;

            }, validatiOptions =>
            {
                validatiOptions.MustRevalidate = true;

            });

            services.AddApiVersioning(options =>
            {
                options.ReportApiVersions = true;
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.DefaultApiVersion = new ApiVersion(1, 0);
                //options.ApiVersionReader = new HeaderApiVersionReader("api-version");

            })

            .AddMvc(options =>
            {
                options.Conventions
                .Controller<BooksController>()
                .HasApiVersion(new ApiVersion(1, 0));
                
                options.Conventions
                .Controller<CategoriesController>()
                .HasApiVersion(new ApiVersion(1, 0));
                options.Conventions
               .Controller<CategoriesController>()
               .HasApiVersion(new ApiVersion(2, 0));

                options.Conventions
                .Controller<WeatherForecastController>()
                .HasDeprecatedApiVersion(new ApiVersion(2, 0));

                options.Conventions
                .Controller<BooksV2Controller>()
                .HasDeprecatedApiVersion(new ApiVersion(2, 0));
            })
            .AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV";
                options.SubstituteApiVersionInUrl = false;
            });

            services.Configure<MvcOptions>(config =>
            {
                // Json Hateoas MediaType
                var systemTextJsonOutputFormatter = config
                .OutputFormatters
                .OfType<NewtonsoftJsonOutputFormatter>()?
                .FirstOrDefault();
               
                if (systemTextJsonOutputFormatter != null)
                {
                    systemTextJsonOutputFormatter.SupportedMediaTypes
                    .Add("application/vnd.bookstore.hateoas+json");

                    systemTextJsonOutputFormatter.SupportedMediaTypes
                    .Add("application/vnd.bookstore.apiroot+json");
                }

                // Xml Hateoas MediaType
                var xmlOutputFormatter = config
                .OutputFormatters
                .OfType<XmlDataContractSerializerOutputFormatter>()?
                .FirstOrDefault();

                if (xmlOutputFormatter is not null)
                {
                    xmlOutputFormatter.SupportedMediaTypes
                    .Add("application/vnd.bookstore.hateoas+xml");

                    xmlOutputFormatter.SupportedMediaTypes
                    .Add("application/vnd.bookstore.apiroot+xml");
                }
            });

            return services;
        }
    }
}
