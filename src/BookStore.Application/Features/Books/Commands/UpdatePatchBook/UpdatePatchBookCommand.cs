using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookStore.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.JsonPatch;

namespace BookStore.Application.Features.Books.Commands.UpdatePatchBook
{
    public record UpdatePatchBookCommand : BooksCommandForManipulation, IRequest<Unit>
    {
        public int Id { get; init; }
        public JsonPatchDocument<Book?>? BookPatch { get; init; }
    }
}
