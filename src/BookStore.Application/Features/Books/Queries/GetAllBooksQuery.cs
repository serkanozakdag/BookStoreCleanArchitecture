using BookStore.Application.Common.Pagination;
using BookStore.Application.DataTransferObjects;
using MediatR;

namespace BookStore.Application.Features.Books.Queries
{

    public record GetAllBooksQuery : PaginationQuery, IRequest<IEnumerable<BookDto>>
    {
    
        public bool TrackChange { get; init; } = false;
    }
}
