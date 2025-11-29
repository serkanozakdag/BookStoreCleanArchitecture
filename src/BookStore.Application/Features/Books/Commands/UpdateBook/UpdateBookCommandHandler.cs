using BookStore.Application.Common.Exceptions;
using BookStore.Application.Common.Interfaces;
using BookStore.Application.Common.Interfaces.EfCore;
using MediatR;

namespace BookStore.Application.Features.Books.Commands.UpdateBook
{
    public class UpdateBookCommandHandler : IRequestHandler<UpdateBookCommand>
    {
        private readonly IRepositoryManager _manager;
        private readonly IloggerService _logger;

        public UpdateBookCommandHandler(IRepositoryManager manager, IloggerService logger)
        {
            _manager = manager;
            _logger = logger;
        }

        public async Task Handle(UpdateBookCommand request, CancellationToken cancellationToken)
        {
            // check entity
            var entity = await _manager.Book.GetOneBookByIdAsync(request.Id, false);


            if (entity is null)
                throw new BookNotFoundException(request.Id);

            entity.Title = request.Title;
            entity.Price = request.Price;

            _manager.Book.Update(entity);
            await _manager.SaveAsync();

        }
    }
}
