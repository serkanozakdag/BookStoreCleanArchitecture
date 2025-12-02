using BookStore.Application.DataTransferObjects;
using FluentValidation;

namespace BookStore.Application.Common.Validators
{
    public class BookValidationForUpdate : BaseBookValidator<BookDtoForUpdate>
    {
        public BookValidationForUpdate()
        {
            RuleFor(b => b.Id)
                .NotEqual(0)
                .WithMessage("Id is a required field.");
        }
    }
}
