using BookStore.Domain.Entities;
using MediatR;

namespace BookStore.Application.Features.Books.Queries
{
    public record GetOneBookByIdQuery : BooksQuary, IRequest<Book>
    {
        public int Id { get; init; }
       
    }
}
