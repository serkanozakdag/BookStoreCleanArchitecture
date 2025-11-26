using BookStore.Domain.Entities;
using MediatR;

namespace BookStore.Application.Features.Books.Commands.UpdateBook
{
    public record UpdateBookCommand : BooksCommandForManipulation, IRequest
    {
        public int Id { get; init; }
    }
}
