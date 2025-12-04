using BookStore.Application.DataTransferObjects;
using MediatR;

namespace BookStore.Application.Features.Books.Commands.UpdateBook
{
    public record UpdateBookCommand : BooksCommand, IRequest<Unit>
    {
        public int Id { get; init; }
    }
}
