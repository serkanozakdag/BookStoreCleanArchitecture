using BookStore.Application.DataTransferObjects;
using BookStore.Domain.Entities;
using MediatR;

namespace BookStore.Application.Features.Books.Queries
{
    public record GetOneBookByIdQuery : BooksQuary, IRequest<BookDto>
    {
        public int Id { get; init; }
       
    }
}
