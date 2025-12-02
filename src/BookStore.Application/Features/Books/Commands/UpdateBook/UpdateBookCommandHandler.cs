using AutoMapper;
using BookStore.Application.Common.Exceptions;
using BookStore.Application.Common.Interfaces;
using BookStore.Application.Common.Interfaces.EfCore;
using BookStore.Application.DataTransferObjects;
using BookStore.Domain.Entities;
using FluentValidation;
using MediatR;

namespace BookStore.Application.Features.Books.Commands.UpdateBook
{
    public class UpdateBookCommandHandler : IRequestHandler<UpdateBookCommand, BookDtoForUpdate>
    {
        private readonly IRepositoryManager _manager;
        private readonly IloggerService _logger;
        private readonly IMapper _mapper;

        private readonly IValidator<BookDtoForUpdate> _validator;
        public UpdateBookCommandHandler(IRepositoryManager manager, IloggerService logger, IMapper mapper, IValidator<BookDtoForUpdate> validator)
        {
            _manager = manager;
            _logger = logger;
            _mapper = mapper;
            _validator = validator;
        }

        public async Task<BookDtoForUpdate> Handle(UpdateBookCommand request, CancellationToken cancellationToken)
        {

            var bookValidation = _mapper.Map<BookDtoForUpdate>(request);
            var results = await _validator.ValidateAsync(bookValidation, cancellationToken);

            if (results.IsValid)
            {
                // check entity
                var entity = await _manager.Book.GetOneBookByIdAsync(request.Id, request.TrackChange);

                if (entity is null)
                    throw new BookNotFoundException(request.Id);


                entity = _mapper.Map<Book>(request);
                _manager.Book.Update(entity);
                await _manager.SaveAsync();
            }
           
            return bookValidation;
        }
    }
}
