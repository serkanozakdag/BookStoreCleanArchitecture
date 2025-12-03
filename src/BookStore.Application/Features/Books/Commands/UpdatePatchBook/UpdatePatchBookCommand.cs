using BookStore.Application.DataTransferObjects;
using BookStore.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.JsonPatch;

namespace BookStore.Application.Features.Books.Commands.UpdatePatchBook
{
    public record UpdatePatchBookCommand : BooksCommand, IRequest<BookDtoForUpdate>
    {
        public int Id { get; init; }
        public JsonPatchDocument<Book?>? BookPatch { get; init; }
    }
}
