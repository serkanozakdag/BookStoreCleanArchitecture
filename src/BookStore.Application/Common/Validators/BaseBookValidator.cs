using BookStore.Application.DataTransferObjects;
using BookStore.Application.Features.Books.Commands;
using FluentValidation;

namespace BookStore.Application.Common.Validators
{
    public abstract class BaseBookValidator<T> : AbstractValidator<T> where T : BooksCommand //BookDtoForManipulation
    {   
        protected  BaseBookValidator() 
        {
        }
        
        public virtual void ValidateCustomRules()
        {
            RuleFor(b => b.Title)
                .NotEmpty().WithMessage("Title is a required field.")
                .MaximumLength(50).WithMessage("Title must consist of at maximum 50 characters")
                .MinimumLength(2).WithMessage("Title must consist of at least 2 characters");

            RuleFor(b => b.Price)
                .NotEmpty().WithMessage("Price is a required field.")
                .ExclusiveBetween(50, 1000).WithMessage("The field Price must be between 50 and 1000");
            
        }
    }
}
