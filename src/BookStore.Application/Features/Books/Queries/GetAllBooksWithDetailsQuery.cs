using BookStore.Application.DataTransferObjects;
using MediatR;

namespace BookStore.Application.Features.Books.Queries
{
    public class GetAllBooksWithDetailsQuery : IRequest<IEnumerable<BookDetailsDto>>
    {

    }
}
