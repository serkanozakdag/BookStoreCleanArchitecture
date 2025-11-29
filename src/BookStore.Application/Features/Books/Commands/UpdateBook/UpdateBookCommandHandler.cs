using AutoMapper;
using BookStore.Application.Common.Exceptions;
using BookStore.Application.Common.Interfaces;
using BookStore.Application.Common.Interfaces.EfCore;
using BookStore.Domain.Entities;
using MediatR;

namespace BookStore.Application.Features.Books.Commands.UpdateBook
{
    public class UpdateBookCommandHandler : IRequestHandler<UpdateBookCommand>
    {
        private readonly IRepositoryManager _manager;
        private readonly IloggerService _logger;
        private readonly IMapper _mapper;
        public UpdateBookCommandHandler(IRepositoryManager manager, IloggerService logger, IMapper mapper)
        {
            _manager = manager;
            _logger = logger;
            _mapper = mapper;
        }

        public async Task Handle(UpdateBookCommand request, CancellationToken cancellationToken)
        {
            // check entity
            var entity = await _manager.Book.GetOneBookByIdAsync(request.Id, false);

            if (entity is null)
                throw new BookNotFoundException(request.Id);

            entity = _mapper.Map<Book>(request);

            _manager.Book.Update(entity);
            await _manager.SaveAsync();

        }
    }
}
