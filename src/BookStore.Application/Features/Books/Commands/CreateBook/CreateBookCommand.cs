using BookStore.Domain.Entities;
using MediatR;

namespace BookStore.Application.Features.Books.Commands.CreateBook
{

    public record CreateBookCommand : BooksCommandForManipulation, IRequest<Book>
    {

    }
}
