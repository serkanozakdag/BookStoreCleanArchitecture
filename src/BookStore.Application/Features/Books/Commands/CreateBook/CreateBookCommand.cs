using BookStore.Application.DataTransferObjects;
using BookStore.Domain.Entities;
using MediatR;

namespace BookStore.Application.Features.Books.Commands.CreateBook
{

    public record CreateBookCommand : BooksCommand, IRequest<BookDto>
    {
        public int CategoryId { get; init; }
    }
}
