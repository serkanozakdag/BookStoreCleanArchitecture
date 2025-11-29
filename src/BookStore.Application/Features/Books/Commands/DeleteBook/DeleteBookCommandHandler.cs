using BookStore.Application.Common.Exceptions;
using BookStore.Application.Common.Interfaces;
using BookStore.Application.Common.Interfaces.EfCore;
using MediatR;

namespace BookStore.Application.Features.Books.Commands.DeleteBook
{
    public class DeleteBookCommandHandler : IRequestHandler<DeleteBookCommand, Unit>
    {
        private readonly IRepositoryManager _manager;
        private readonly IloggerService _logger;

        public DeleteBookCommandHandler(IRepositoryManager manager, IloggerService logger)
        {
            _manager = manager;
            _logger = logger;
        }

        public async Task<Unit> Handle(DeleteBookCommand request, CancellationToken cancellationToken)
        {

            // check entity 
            var entity = await _manager.Book.GetOneBookByIdAsync(request.id, false);

            if (entity is null)
                throw new BookNotFoundException(request.id);
               
            _manager.Book.DeleteOneBook(entity);
            await _manager.SaveAsync(); ;
            return Unit.Value;

        }
    }
}
