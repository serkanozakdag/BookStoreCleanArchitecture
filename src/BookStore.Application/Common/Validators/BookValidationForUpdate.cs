using BookStore.Application.Features.Books.Commands.UpdateBook;
using FluentValidation;

namespace BookStore.Application.Common.Validators
{
    public class BookValidationForUpdate : BaseBookValidator<UpdateBookCommand>
    {
        public BookValidationForUpdate()
        {
            ValidateCustomRules();
        }
        public override void ValidateCustomRules()
        {
            RuleFor(b => b.Id)
                .NotEqual(0)
                .WithMessage("Id is a required field.");

            base.ValidateCustomRules();
        }
    }
}
