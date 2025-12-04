using BookStore.Application.Common.Exceptions;
using BookStore.Application.Common.Interfaces.EfCore;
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
                throw new BookNotFoundException(request.Id);

            request.BookPatch?.ApplyTo(entity);

            _manager.Book.Update(entity);
            await _manager.SaveAsync();

            return Unit.Value;
        }

    }
}
