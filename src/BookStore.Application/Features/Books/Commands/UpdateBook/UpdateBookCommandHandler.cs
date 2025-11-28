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
            {
                string errorMessage = $"Book with id:{request.Id} could not found.";
                _logger.LogInfo(errorMessage);
                throw new Exception(errorMessage);
            }


            entity.Title = request.Title;
            entity.Price = request.Price;

            _manager.Book.Update(entity);
            await _manager.SaveAsync();

        }
    }
}
