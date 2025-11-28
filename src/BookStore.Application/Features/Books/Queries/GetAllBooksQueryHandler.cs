using BookStore.Application.Common.Interfaces.EfCore;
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

           // throw new Exception("Just for testing Error Middleware integration");
            return await _manager.Book.GetAllBooksAsync(request.TrackChange);

        }
    }
}
