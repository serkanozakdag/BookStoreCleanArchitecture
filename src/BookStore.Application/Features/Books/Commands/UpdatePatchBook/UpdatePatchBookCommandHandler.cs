using BookStore.Application.Common.Interfaces;
using BookStore.Application.Interfaces;
using BookStore.Domain.Entities;
using MediatR;

namespace BookStore.Application.Features.Books.Commands.UpdatePatchBook
{
    public record UpdatePatchBookCommandHandler : IRequestHandler<UpdatePatchBookCommand, Unit>
    {
        private readonly IRepositoryManager _manager;
        private readonly IloggerService _logger;

        public UpdatePatchBookCommandHandler(IRepositoryManager manager, IloggerService logger)
        {
            _manager = manager;
            _logger = logger;
        }

        public async Task<Unit> Handle(UpdatePatchBookCommand request, CancellationToken cancellationToken)
        {
            var entity = await _manager.Book.GetOneBookByIdAsync(request.Id, request.TrackChange);

            if (entity is null)
            {
                string errorMessage = $"Book with id:{request.Id} could not found.";
                _logger.LogError(errorMessage);
                throw new Exception(errorMessage);
            }
                

            request.BookPatch?.ApplyTo(entity);
            await UpdateOneBook(request.Id, entity, true);

            return Unit.Value;


        }
        private async Task UpdateOneBook(int id , Book book , bool trackChanges)
        {
            var entity = await _manager.Book.GetOneBookByIdAsync(id, trackChanges);
            if (entity is null)
                throw new Exception($"Book with id:{id} could not found.");

            entity.Title = book.Title;
            entity.Price = book.Price;
            _manager.Book.Update(entity);
            await _manager.SaveAsync();
        }
    }
}
