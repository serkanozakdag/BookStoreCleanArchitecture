using BookStore.Application.Features.Books.Commands.UpdatePatchBook;
using FluentValidation;

namespace BookStore.Application.Common.Validators
{
    public class BookValidationForPatchUpdate : BaseBookValidator<UpdatePatchBookCommand>
    {
        public BookValidationForPatchUpdate()
        {
            ValidateCustomRules();
        }
        public override void ValidateCustomRules()
        {  
         
            RuleForEach(x => x.BookPatch.Operations).Custom((operation, context) =>
            {
               
                if (operation.path.Equals("price", StringComparison.OrdinalIgnoreCase))


                    if (operation.value is string priceBetween && (Convert.ToDecimal(priceBetween) < 50 || Convert.ToDecimal(priceBetween) > 1000))
                    {
                        context.AddFailure("The field Price must be between 50 and 1000.");

                    }

                    else if (operation.value is string price && Convert.ToDecimal(price) <= 0)
                    {
                        context.AddFailure("Price is a required field.");
                    }

                if (operation.path.Equals("title", StringComparison.OrdinalIgnoreCase))
                {
                    if (string.IsNullOrWhiteSpace(operation.value?.ToString()))
                    {
                        context.AddFailure("Title is a required field.");
                    }
                    else if (operation.value?.ToString().Length <= 2)
                    {
                        context.AddFailure("Title must consist of at least 2 characters");
                    }
                    else if (operation.value?.ToString().Length > 50)
                    {
                        context.AddFailure("Title must consist of at maximum 50 characters");
                    }
                }

                // İzin verilmeyen path
                var allowedPaths = new[] { "title", "price" };
                if (!allowedPaths.Contains(operation.path, StringComparer.OrdinalIgnoreCase))
                {
                    context.AddFailure(operation.path);
                }
            });
        }
    }
}
