using System.ComponentModel.DataAnnotations;
using MediatR;

namespace BookStore.Application.Features.Books.Commands.UpdateBook
{
    public record UpdateBookCommand : BooksCommandForManipulation, IRequest
    {
        [Required]
        public int Id { get; init; }
    }
}
