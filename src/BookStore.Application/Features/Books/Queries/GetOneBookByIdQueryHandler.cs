using BookStore.Application.Common.Exceptions;
using BookStore.Application.Common.Interfaces.EfCore;
using BookStore.Domain.Entities;
using MediatR;

namespace BookStore.Application.Features.Books.Queries
{
    public class GetOneBookByIdQueryHandler : IRequestHandler<GetOneBookByIdQuery, Book?>
    {
        private readonly IRepositoryManager _manager;

        public GetOneBookByIdQueryHandler(IRepositoryManager manager)
        {
            _manager = manager;
        }

        public async Task<Book?> Handle(GetOneBookByIdQuery request, CancellationToken cancellationToken)
        {
            var book = await _manager.Book.GetOneBookByIdAsync(request.Id, request.TrackChange);
            
            if (book is null)
                throw new BookNotFoundException(request.Id);
            return  book;

        }
    }
}
