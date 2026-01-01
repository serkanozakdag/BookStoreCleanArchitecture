using System.Net;
using System.Text;
using AspNetCoreRateLimit;
using BookStore.Presentation.ActionFilters;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Presentation.ActionFilters;



namespace BookStore.WebApi.Extensions
{
    public static class ServiceExtensions
    {
        public static void ConfigureActionFilter(this IServiceCollection services)
        {
            services.AddSingleton<LogFilterAttribute>();
            services.AddScoped<ValidateMediaTypeAttirubute>();
        }
        public static void ConfigureCors(this IServiceCollection services)
        {
            services.AddCors(options =>
            {
                options.AddPolicy("CorsPolicy", builder =>
                    builder.AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader()
                    .WithExposedHeaders("X-Pagination")
                );
            });
        }
        public static void ConfigureRateLimitingOptions(this IServiceCollection services, IConfiguration configuration)
        {
            //services.AddMemoryCache();
            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = configuration.GetConnectionString("Redis:ConnectionString");
                options.InstanceName = "BookStore:";
            });

            //Client IP ve Host forwarding
            services.Configure<ForwardedHeadersOptions>(options =>
            {
                options.ForwardedHeaders =
                    ForwardedHeaders.XForwardedFor |
                    ForwardedHeaders.XForwardedProto;

                // Docker bridge network için
                options.KnownNetworks.Add(new Microsoft.AspNetCore.HttpOverrides.IPNetwork(IPAddress.Parse("172.18.0.0"), 16));
            });

            //Rate Limiting (Redis)
            services.Configure<IpRateLimitOptions>(configuration.GetSection("IpRateLimiting"));
            services.AddSingleton<IRateLimitCounterStore, DistributedCacheRateLimitCounterStore>();
            services.AddSingleton<IIpPolicyStore, DistributedCacheIpPolicyStore>();
            services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();
            services.AddSingleton<IProcessingStrategy, AsyncKeyLockProcessingStrategy>();

        }
        public static void ConfigureJWT(this IServiceCollection services, IConfiguration configuration)
        {
            var jwtSettings = configuration.GetSection("JwtSettings");
            var secretKey = jwtSettings["secretKey"];

            services.AddAuthentication(opt =>
            {
                opt.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                opt.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtSettings["validIssuer"],
                    ValidAudience = jwtSettings["validAudience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
                }
            );
        }
        public static void ConfigureOpenApi(this IServiceCollection services)
        {
            services.AddOpenApi("v1", options =>
            {
                options.ShouldInclude = (description) => description.GroupName == "v1";

                options.AddDocumentTransformer((document, context, cancellationToken) =>
                {

                    document.Info = new OpenApiInfo
                    {
                        Title = "Bookstore API (Modern)",
                        Version = "v1",
                        Description = "BookStore Asp.NetCore Web APi dökümantasyonu",
                        TermsOfService = new Uri("https://github.com/serkanozakdag"),

                        Contact = new OpenApiContact()
                        {
                            Name = "Serkan Özakdağ",
                            Email = "serkanozakdag@gmail.com",
                            Url = new Uri("https://github.com/serkanozakdag")

                        }
                    };

                    return Task.CompletedTask;
                });
                options.AddDocumentTransformer((document, context, cancellationToken) =>
                {
                    var scheme = new OpenApiSecurityScheme
                    {
                        In = ParameterLocation.Header,
                        Type = SecuritySchemeType.ApiKey,
                        Description = "JWT Token giriniz: Bearer {token}",
                        Scheme = "bearer",
                        BearerFormat = "JWT",
                        Name = "Authorization"

                    };
                    document.Components ??= new OpenApiComponents();
                    document.Components.SecuritySchemes.Add("Bearer", scheme);

                    var reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    };
                    document.SecurityRequirements.Add(new OpenApiSecurityRequirement
                    {
                        [new OpenApiSecurityScheme { Reference = reference }] = Array.Empty<string>()
                    });

                    return Task.CompletedTask;
                });

                options.AddOperationTransformer((operation, context, cancellationToken) =>
                {

                    var queryVersionParam = operation.Parameters
                        .FirstOrDefault(p => p.Name == "api-version" && p.In == ParameterLocation.Query);

                    if (queryVersionParam != null)
                    {
                        operation.Parameters.Remove(queryVersionParam);
                    }

                    operation.Parameters.Add(new OpenApiParameter
                    {
                        Name = "api-version",
                        Description = "Api Versiyonu",
                        In = ParameterLocation.Header,
                        Required = true,
                        Schema = new OpenApiSchema { Type = "string", Default = new OpenApiString("1.0") }
                    });
                    return Task.CompletedTask;
                });
                options.AddOperationTransformer((operation, context, cancellationToken) =>
                {
                    var controllerName = context.Description.ActionDescriptor.RouteValues["controller"];

                    if (controllerName.ToLower() == "root")
                    {
                        operation.Parameters ??= new List<OpenApiParameter>();
                        operation.Parameters.Add(new OpenApiParameter
                        {
                            Name = "Accept",
                            In = ParameterLocation.Header,
                            Required = true,
                            Description = "API Root için özel medya tipi",
                            Schema = new OpenApiSchema { Type = "string", Default = new OpenApiString("application/vnd.bookstore.apiroot+json") }
                        });

                    }
                    if (controllerName.ToLower() == "books")
                    {
                        operation.Parameters ??= new List<OpenApiParameter>();
                        operation.Parameters.Add(new OpenApiParameter { Name = "Accept", In = ParameterLocation.Header, Schema = new OpenApiSchema { Type = "string", Default = new OpenApiString("application/json") } });
                        operation.Parameters.Add(new OpenApiParameter { Name = "Accept", In = ParameterLocation.Header, Schema = new OpenApiSchema { Type = "string", Default = new OpenApiString("application/xml") } });
                        operation.Parameters.Add(new OpenApiParameter { Name = "Accept", In = ParameterLocation.Header, Schema = new OpenApiSchema { Type = "string", Default = new OpenApiString("application/vnd.bookstore.hateoas+xml") } });
                        operation.Parameters.Add(new OpenApiParameter { Name = "Accept", In = ParameterLocation.Header, Schema = new OpenApiSchema { Type = "string", Default = new OpenApiString("application/vnd.bookstore.hateoas+json") } });
                    }
                    return Task.CompletedTask;
                });

            });
            services.AddOpenApi("v2", options =>
            {
                options.ShouldInclude = (description) => description.GroupName == "v2";
                options.AddDocumentTransformer((document, context, cancellationToken) =>
                {
                    document.Info = new OpenApiInfo
                    {
                        Title = "Bookstore API (Legacy)",
                        Version = "v2",
                        Description = "BookStore Asp.NetCore Web APi dökümantasyonu",
                        TermsOfService = new Uri("https://github.com/serkanozakdag"),

                        Contact = new OpenApiContact()
                        {
                            Name = "Serkan Özakdağ",
                            Email = "serkanozakdag@gmail.com",
                            Url = new Uri("https://github.com/serkanozakdag")

                        }
                    };

                    return Task.CompletedTask;
                });
            });
        }
    }
}
