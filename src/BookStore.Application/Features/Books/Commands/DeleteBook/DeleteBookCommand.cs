using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace BookStore.Application.Features.Books.Commands.DeleteBook
{
    public record DeleteBookCommand : BooksCommandForManipulation, IRequest
    {
        public int Id { get; init; }
    }
}
