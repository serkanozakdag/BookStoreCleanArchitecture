using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace BookStore.Application.Features.Books.Commands.DeleteBook
{
    public record DeleteBookCommand(int id) : IRequest<Unit>;
 
}
