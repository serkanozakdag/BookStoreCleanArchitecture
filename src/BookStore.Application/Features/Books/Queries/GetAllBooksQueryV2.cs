using BookStore.Application.DataTransferObjects;
using MediatR;

namespace BookStore.Application.Features.Books.Queries
{
    public record GetAllBooksQueryV2 : IRequest<IEnumerable<BookDto>>
    {
        public bool TrackChange { get; init; } = false;
    }
}
