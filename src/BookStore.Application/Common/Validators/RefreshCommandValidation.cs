using BookStore.Application.Features.Authentication.Commands.Refresh;
using FluentValidation;

namespace BookStore.Application.Common.Validators
{
    public class RefreshCommandValidation : AbstractValidator<RefreshCommand>
    {
        public RefreshCommandValidation()
        {
            RuleFor(token => token.AccessToken)
                .NotEmpty()
                .WithMessage("AccessToken is required.");
            RuleFor(token => token.RefreshToken)
                .NotEmpty()
                .WithMessage("RefreshToken is required.");
        }
    }
}
