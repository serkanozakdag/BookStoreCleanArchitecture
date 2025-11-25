using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookStore.Application.Interfaces;
using BookStore.Domain.Entities;
using MediatR;

namespace BookStore.Application.Features.Books.Queries
{
    public class GetAllBooksQueryHandler : IRequestHandler<GetAllBooksQuery, IEnumerable<Book>>
    {
        private IRepositoryManager _manager;

        public GetAllBooksQueryHandler(IRepositoryManager manager)
        {
            _manager = manager;
        }

        public async Task<IEnumerable<Book>> Handle(GetAllBooksQuery request, CancellationToken cancellationToken)
        {
           
            return await _manager.Book.GetAllBooksAsync(request.TrackChange);
            
        }
    }
}
