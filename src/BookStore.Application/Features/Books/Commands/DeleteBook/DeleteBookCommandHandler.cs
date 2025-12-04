using BookStore.Application.Common.Interfaces;
using BookStore.Application.Common.Interfaces.EfCore;
using MediatR;

namespace BookStore.Application.Features.Books.Commands.DeleteBook
{
    public class DeleteBookCommandHandler : IRequestHandler<DeleteBookCommand, Unit>
    {
        private readonly IRepositoryManager _manager;
        private readonly IBookLookupService _lookup;

        public DeleteBookCommandHandler(IRepositoryManager manager, IBookLookupService lookup)
        {
            _manager = manager;
            _lookup = lookup;
        }

        public async Task<Unit> Handle(DeleteBookCommand request, CancellationToken cancellationToken)
        {
            var entity = await _lookup.GetOneBookAndCheckExists(request.id, false);

            _manager.Book.DeleteOneBook(entity);
            await _manager.SaveAsync(); ;
            return Unit.Value;

        }
    }
}
