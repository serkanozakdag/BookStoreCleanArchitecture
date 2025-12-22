using BookStore.Application.Features.Authentication.Commands;
using FluentValidation;

namespace BookStore.Application.Common.Validators
{
    public class AuthValidation : AbstractValidator<AuthCommand>
    {
        public AuthValidation()
        {
            RuleFor(b => b.UserName)
               .NotEmpty()
               .WithMessage("Username is required.");

            RuleFor(u => u.Password)
                .NotEmpty()
                .WithMessage("Password is required.");
        }
    }
}
