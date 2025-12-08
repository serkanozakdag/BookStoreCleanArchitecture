using BookStore.Application.Common.Pagination;
using BookStore.Application.DataTransferObjects;
using MediatR;

namespace BookStore.Application.Features.Books.Queries
{

    public record GetAllBooksQuery : PaginationQuery, IRequest<PagedResult<BookDto>>
    {

        public uint MinPrice { get; init; }
        public uint MaxPrice { get; init; }
        public bool ValidatePriceRange => MaxPrice > MinPrice;

        public bool TrackChange { get; init; } = false;
    }
}
