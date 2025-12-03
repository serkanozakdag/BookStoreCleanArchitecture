using AutoMapper;
using BookStore.Application.Common.Exceptions;
using BookStore.Application.Common.Interfaces;
using BookStore.Application.Common.Interfaces.EfCore;
using BookStore.Application.DataTransferObjects;
using FluentValidation;
using MediatR;

namespace BookStore.Application.Features.Books.Commands.UpdatePatchBook
{
    public record UpdatePatchBookCommandHandler : IRequestHandler<UpdatePatchBookCommand, BookDtoForUpdate>
    {
        private readonly IRepositoryManager _manager;
        private readonly IloggerService _logger;
        private readonly IMapper _mapper;
        private readonly IValidator<BookDtoForUpdate> _validator;

        public UpdatePatchBookCommandHandler(IRepositoryManager manager, IloggerService logger, IMapper mapper, IValidator<BookDtoForUpdate> validator)
        {
            _manager = manager;
            _logger = logger;
            _mapper = mapper;
            _validator = validator;
        }

        public async Task<BookDtoForUpdate> Handle(UpdatePatchBookCommand request, CancellationToken cancellationToken)
        {
            var entity = await _manager.Book.GetOneBookByIdAsync(request.Id, request.TrackChange);

            if (entity is null)
                throw new BookNotFoundException(request.Id);

            request.BookPatch?.ApplyTo(entity);


            var bookValidation = _mapper.Map<BookDtoForUpdate>(entity);
            var results = await _validator.ValidateAsync(bookValidation, cancellationToken);

            if (results.IsValid)
            {
                _manager.Book.Update(entity);
                await _manager.SaveAsync();
            }

            return bookValidation;
        }

    }
}
