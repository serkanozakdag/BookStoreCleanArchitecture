using AutoMapper;
using BookStore.Application.Common.Exceptions;
using BookStore.Application.Common.Filtering;
using BookStore.Application.Common.Interfaces.EfCore;
using BookStore.Application.Common.Pagination;
using BookStore.Application.DataTransferObjects;
using MediatR;

namespace BookStore.Application.Features.Books.Queries
{
    public class GetAllBooksQueryHandler : IRequestHandler<GetAllBooksQuery, PagedResult<BookDto?>>
    {
        private readonly IRepositoryManager _manager;
        private readonly IMapper _mapper;

        public GetAllBooksQueryHandler(IRepositoryManager manager, IMapper mapper)
        {
            _manager = manager;
            _mapper = mapper;
        }

        public async Task<PagedResult<BookDto?>> Handle(GetAllBooksQuery request, CancellationToken cancellationToken)
        {
            if (!request.ValidatePriceRange)
                throw new PriceOutofRangeBadRequestException();
            
            var bookFilter = _mapper.Map<BookFilter>(request);
            var entities = await _manager.Book.GetAllBooksAsync(bookFilter, request.TrackChange);
            
            return _mapper.Map<PagedResult<BookDto?>>(entities);

        }
    }
}
