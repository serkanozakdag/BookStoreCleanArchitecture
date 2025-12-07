using BookStore.Application.Features.Books.Queries;
using FluentValidation;

namespace BookStore.Application.Common.Pagination
{
    public class PaginationQueryValidator : AbstractValidator<GetAllBooksQuery>
    {
        public PaginationQueryValidator()
        {
            RuleFor(x => x.PageNumber)
                .GreaterThan(0);
            
            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 10);
        }
    }
}
