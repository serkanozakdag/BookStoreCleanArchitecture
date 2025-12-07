using BookStore.Application.DataTransferObjects;
using BookStore.Domain.Entities;
using MediatR;

namespace BookStore.Application.Features.Books.Queries
{
    public record GetOneBookByIdQuery : IRequest<BookDto>
    {
        public int Id { get; init; }
        public bool TrackChange { get; init; } = false;
    }
}
