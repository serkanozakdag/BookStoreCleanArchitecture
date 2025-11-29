using AutoMapper;
using BookStore.Application.Common.Interfaces.EfCore;
using BookStore.Domain.Entities;
using MediatR;

namespace BookStore.Application.Features.Books.Commands.CreateBook
{

    public class CreateBookCommandHandler : IRequestHandler<CreateBookCommand, Book>
    {
        private readonly IRepositoryManager _manager;
        private readonly IMapper _mapper;
        public CreateBookCommandHandler(IRepositoryManager manager, IMapper mapper)
        {
            _manager = manager;
            _mapper = mapper;
        }
        public async Task<Book> Handle(CreateBookCommand request, CancellationToken cancellationToken)
        {
            if (request is null)
                throw new ArgumentNullException(nameof(request));

            var book = _mapper.Map<Book>(request);

            _manager.Book.CreateOneBook(book);
            await _manager.SaveAsync();
            return book;
        }
    }
}
