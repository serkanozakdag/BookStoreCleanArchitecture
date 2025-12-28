using AutoMapper;
using BookStore.Application.Common.Interfaces;
using BookStore.Application.Common.Interfaces.EfCore;
using BookStore.Application.DataTransferObjects;
using BookStore.Domain.Entities;
using MediatR;

namespace BookStore.Application.Features.Books.Commands.CreateBook
{

    public class CreateBookCommandHandler : IRequestHandler<CreateBookCommand, BookDto>
    {
        private readonly IRepositoryManager _manager;
        private readonly ICategoryLookupService _lookup;
        private readonly IMapper _mapper;

        public CreateBookCommandHandler(IRepositoryManager manager, IMapper mapper, ICategoryLookupService lookup)
        {
            _manager = manager;
            _mapper = mapper;
            _lookup = lookup;
        }

        public async Task<BookDto> Handle(CreateBookCommand request, CancellationToken cancellationToken)
        {
            await _lookup.GetOneCategoryAndCheckExists(request.CategoryId, false);
            var entity = _mapper.Map<Book>(request);
            
            _manager.Book.CreateOneBook(entity);
            await _manager.SaveAsync();

            return _mapper.Map<BookDto>(entity);
        }
    }
}
