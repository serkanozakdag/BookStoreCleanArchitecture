using BookStore.Application.Common.Pagination;
using BookStore.Application.Common.Shorting;
using BookStore.Application.DataTransferObjects;
using MediatR;

namespace BookStore.Application.Features.Books.Queries
{

    public record GetAllBooksQuery : PaginationQuery, IRequest<PagedResult<BookDto>>
    {
        public GetAllBooksQuery()
        {
            OrderBy = "Id";
        }

        public decimal MinPrice { get; init; }
        public decimal MaxPrice { get; init; } = 1000;
        public string? SearchTerm { get; set; }
        public string? OrderBy { get; set; }
        public bool TrackChange { get; init; } = false;
        public string? Fields { get; init; }


    }
}
