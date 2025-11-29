using AutoMapper;
using BookStore.Application.Common.Exceptions;
using BookStore.Application.Common.Interfaces;
using BookStore.Application.Common.Interfaces.EfCore;
using BookStore.Domain.Entities;
using MediatR;

namespace BookStore.Application.Features.Books.Commands.UpdatePatchBook
{
    public record UpdatePatchBookCommandHandler : IRequestHandler<UpdatePatchBookCommand, Unit>
    {
        private readonly IRepositoryManager _manager;
        private readonly IloggerService _logger;
        private readonly IMapper _mapper;

        public UpdatePatchBookCommandHandler(IRepositoryManager manager, IloggerService logger, IMapper mapper)
        {
            _manager = manager;
            _logger = logger;
            _mapper = mapper;
        }

        public async Task<Unit> Handle(UpdatePatchBookCommand request, CancellationToken cancellationToken)
        {
            var entity = await _manager.Book.GetOneBookByIdAsync(request.Id, request.TrackChange);

            if (entity is null)
                throw new BookNotFoundException(request.Id);

            request.BookPatch?.ApplyTo(entity);
            await UpdateOneBook(request.Id, entity, true);

            return Unit.Value;
        }
        private async Task UpdateOneBook(int id, Book book, bool trackChanges)
        {
            var entity = await _manager.Book.GetOneBookByIdAsync(id, trackChanges);
            if (entity is null)
                throw new BookNotFoundException(id);
           entity = _mapper.Map<Book>(book);

            _manager.Book.Update(entity);
            await _manager.SaveAsync();
        }
    }
}
