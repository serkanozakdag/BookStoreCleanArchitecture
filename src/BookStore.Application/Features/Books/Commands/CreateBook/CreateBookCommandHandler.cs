using AutoMapper;
using BookStore.Application.Common.Interfaces.EfCore;
using BookStore.Application.DataTransferObjects;
using BookStore.Domain.Entities;
using MediatR;

namespace BookStore.Application.Features.Books.Commands.CreateBook
{

    public class CreateBookCommandHandler : IRequestHandler<CreateBookCommand, BookDto>
    {
        private readonly IRepositoryManager _manager;
        private readonly IMapper _mapper;
        
        public CreateBookCommandHandler(IRepositoryManager manager, IMapper mapper)
        {
            _manager = manager;
            _mapper = mapper;
        }

        public async Task<BookDto> Handle(CreateBookCommand request, CancellationToken cancellationToken)
        {
            if (request is null)
                throw new ArgumentNullException(nameof(request));

            var bookDto = _mapper.Map<BookDto>(request);
            _manager.Book.CreateOneBook(_mapper.Map<Book>(bookDto));
            await _manager.SaveAsync();

            return bookDto;
        }
    }
}
