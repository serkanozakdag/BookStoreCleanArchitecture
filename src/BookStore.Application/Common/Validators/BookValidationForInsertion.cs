using System.Runtime.CompilerServices;
using BookStore.Application.Features.Books.Commands.CreateBook;
using FluentValidation;

namespace BookStore.Application.Common.Validators
{
    public class BookValidationForInsertion : BaseBookValidator<CreateBookCommand>
    {
        public BookValidationForInsertion()
        {
            ValidateCustomRules();
        }
        public override void ValidateCustomRules()
        {
            base.ValidateCustomRules();
        }
    }
}
