using System.ComponentModel.DataAnnotations;
using BookStore.Application.Common.Exceptions;
using BookStore.Application.Common.Interfaces;
using BookStore.Presentation.Models;
using Microsoft.AspNetCore.Diagnostics;

namespace BookStore.WebApi.Extensions
{
    public static class ExceptionMiddlewareExtensions
    {
        public static void ConfigureExceptionHandler(this WebApplication app, IloggerService logger)
        {
            app.UseExceptionHandler(appError =>
            {
                appError.Run(async context =>
                {
                    context.Response.ContentType = "application/json";
                    var contextFeature = context.Features.Get<IExceptionHandlerFeature>();
                    if (contextFeature is not null)
                    {
                        context.Response.StatusCode = contextFeature.Error switch
                        {
                            NotFoundException => StatusCodes.Status404NotFound,
                            ValidationException => StatusCodes.Status422UnprocessableEntity,
                            _ => StatusCodes.Status500InternalServerError
                        };

                        logger.LogError(contextFeature.Error, $"Something went wrong: {contextFeature.Error.Message}");

                        if (contextFeature?.Error is CustomValidateException customValidateException)
                        {
                            await context
                            .Response
                            .WriteAsJsonAsync(customValidateException.ProblemDetails);
                        }
                        else
                        {
                            await context
                            .Response
                            .WriteAsync(new ErrorDetails
                            {
                                StatusCode = context.Response.StatusCode,
                                Message = contextFeature.Error.Message
                            }.ToString() ?? string.Empty);
                        }

                    }
                });
            });

        }

    }
}
