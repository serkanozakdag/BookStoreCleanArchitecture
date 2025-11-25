using BookStore.Application.Interfaces;
using BookStore.Domain.Entities;
using MediatR;

namespace BookStore.Application.Features.Books.Commands.CreateBook
{

    public class CreateBookCommandHandler : IRequestHandler<CreateBookCommand,Book>
    {
        private readonly IRepositoryManager _manager;
        public CreateBookCommandHandler(IRepositoryManager manager)
        {
            _manager = manager;
        }
        public async Task<Book> Handle(CreateBookCommand request, CancellationToken cancellationToken)
        {
            var entity = new Book 
            { 
                Price = request.Price, 
                Title = request.Title 
            };

            if (request.Title is null)
                throw new ArgumentNullException(nameof(entity));
            
            _manager.Book.CreateOneBook(entity);
            await _manager.SaveAsync();
            return entity;
        }
    }
}
