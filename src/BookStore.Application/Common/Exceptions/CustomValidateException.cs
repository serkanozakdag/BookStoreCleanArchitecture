using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Application.Common.Exceptions
{
    public class CustomValidateException : ValidationException
    {
        public ValidationProblemDetails ProblemDetails { get; }

        public CustomValidateException(ValidationProblemDetails problemDetails)
        {
            this.ProblemDetails = problemDetails;
        }
    }
}
