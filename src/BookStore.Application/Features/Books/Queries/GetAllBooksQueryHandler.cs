using AutoMapper;
using BookStore.Application.Common.Exceptions;
using BookStore.Application.Common.Filtering;
using BookStore.Application.Common.Interfaces.EfCore;
using BookStore.Application.Common.Pagination;
using BookStore.Application.DataTransferObjects;
using MediatR;

namespace BookStore.Application.Features.Books.Queries
{
    public class GetAllBooksQueryHandler : IRequestHandler<GetAllBooksQuery, PagedResult<BookDto>>,
        IRequestHandler<GetAllBooksQueryV2, IEnumerable<BookDto>>
    {
        private readonly IRepositoryManager _manager;
        private readonly IMapper _mapper;

        public GetAllBooksQueryHandler(IRepositoryManager manager, IMapper mapper)
        {
            _manager = manager;
            _mapper = mapper;
        }

        //Api V1
        public async Task<PagedResult<BookDto>> Handle(GetAllBooksQuery request, CancellationToken cancellationToken)
        {
            var bookFilter = _mapper.Map<BookFilter>(request);

            if (!bookFilter.ValidatePriceRange)
                throw new PriceOutofRangeBadRequestException();


            var entities = await _manager.Book.GetAllBooksAsync(bookFilter, request.TrackChange);

            return _mapper.Map<PagedResult<BookDto>>(entities);

        }

        //Api V2
        public async Task<IEnumerable<BookDto>> Handle(GetAllBooksQueryV2 request, CancellationToken cancellationToken) =>
        _mapper.Map<IEnumerable<BookDto>>(await
             _manager
                 .Book
                 .GetAllBooksAsync(request.TrackChange));
    }
}
