using BookStore.Application.DataTransferObjects;
using MediatR;

namespace BookStore.Application.Features.Books.Queries
{

    public record GetAllBooksQuery : BooksQuary, IRequest<IEnumerable<BookDto>>
    {

    }
}
