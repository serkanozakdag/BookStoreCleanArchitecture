using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookStore.Domain.Entities;
using MediatR;

namespace BookStore.Application.Features.Books.Queries
{

    public record GetAllBooksQuery :BooksQuary ,IRequest<IEnumerable<Book>>
    {
        
    }
}
