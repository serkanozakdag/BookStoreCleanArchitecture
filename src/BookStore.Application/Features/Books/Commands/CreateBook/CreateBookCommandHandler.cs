using AutoMapper;
using BookStore.Application.Common.Interfaces.EfCore;
using BookStore.Application.DataTransferObjects;
using BookStore.Domain.Entities;
using FluentValidation;
using MediatR;

namespace BookStore.Application.Features.Books.Commands.CreateBook
{

    public class CreateBookCommandHandler : IRequestHandler<CreateBookCommand, BookDtoForInsertion>
    {
        private readonly IRepositoryManager _manager;
        private readonly IMapper _mapper;
        private readonly IValidator<BookDtoForInsertion> _validator;
        public CreateBookCommandHandler(IRepositoryManager manager, IMapper mapper, IValidator<BookDtoForInsertion> validator)
        {
            _manager = manager;
            _mapper = mapper;
            _validator = validator;
        }
        public async Task<BookDtoForInsertion> Handle(CreateBookCommand request, CancellationToken cancellationToken)
        {
            if (request is null)
                throw new ArgumentNullException(nameof(request));

            var bookValidation = _mapper.Map<BookDtoForInsertion>(request);

            var results = await _validator.ValidateAsync(bookValidation, cancellationToken);

            if (results.IsValid)
            {
                _manager.Book.CreateOneBook(_mapper.Map<Book>(bookValidation));
                await _manager.SaveAsync();
            }

            return bookValidation;
        }
    }
}
