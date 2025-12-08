using BookStore.Application.Common.Pagination;
using BookStore.Application.DataTransferObjects;
using MediatR;

namespace BookStore.Application.Features.Books.Queries
{

    public record GetAllBooksQuery : PaginationQuery, IRequest<PagedResult<BookDto>>
    {

        public decimal MinPrice { get; init; }
        public decimal MaxPrice { get; init; } = 1000;
        public string? SearchTerm { get; set; }
        public bool ValidatePriceRange => MaxPrice > MinPrice;

        public bool TrackChange { get; init; } = false;
    }
}
