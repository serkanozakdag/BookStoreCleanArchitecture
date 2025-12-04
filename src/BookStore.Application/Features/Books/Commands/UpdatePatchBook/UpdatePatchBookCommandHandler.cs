using BookStore.Application.Common.Exceptions;
using BookStore.Application.Common.Interfaces;
using BookStore.Application.Common.Interfaces.EfCore;
using MediatR;

namespace BookStore.Application.Features.Books.Commands.UpdatePatchBook
{
    public record UpdatePatchBookCommandHandler : IRequestHandler<UpdatePatchBookCommand, Unit>
    {
        private readonly IRepositoryManager _manager;
        private readonly IBookLookupService _lookup;

        public UpdatePatchBookCommandHandler(IRepositoryManager manager, IBookLookupService lookup)
        {
            _manager = manager;
            _lookup = lookup;
        }

        public async Task<Unit> Handle(UpdatePatchBookCommand request, CancellationToken cancellationToken)
        {
            var entity = await _lookup.GetOneBookAndCheckExists(request.Id,request.TrackChange);

            request.BookPatch?.ApplyTo(entity);

            _manager.Book.Update(entity);
            await _manager.SaveAsync();

            return Unit.Value;
        }

    }
}
