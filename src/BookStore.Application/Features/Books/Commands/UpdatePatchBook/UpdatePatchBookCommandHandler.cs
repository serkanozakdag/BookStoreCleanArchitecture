using BookStore.Application.Interfaces;
using BookStore.Domain.Entities;
using MediatR;

namespace BookStore.Application.Features.Books.Commands.UpdatePatchBook
{
    public record UpdatePatchBookCommandHandler : IRequestHandler<UpdatePatchBookCommand, Unit>
    {
        private readonly IRepositoryManager _manager;

        public UpdatePatchBookCommandHandler(IRepositoryManager manager)
        {
            _manager = manager;
        }

        public async Task<Unit> Handle(UpdatePatchBookCommand request, CancellationToken cancellationToken)
        {
            var entity = await _manager.Book.GetOneBookByIdAsync(request.Id, request.TrackChange);

            if (entity is null)
                throw new Exception($"Book with id:{request.Id} could not found.");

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
