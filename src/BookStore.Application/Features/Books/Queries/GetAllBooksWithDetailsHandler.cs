using AutoMapper;
using BookStore.Application.Common.Interfaces.EfCore;
using BookStore.Application.DataTransferObjects;
using MediatR;

namespace BookStore.Application.Features.Books.Queries
{
    public class GetAllBooksWithDetailsHandler : IRequestHandler<GetAllBooksWithDetailsQuery, IEnumerable<BookDetailsDto>>
    {
        private readonly IRepositoryManager _manager;
        private readonly IMapper _mapper;

        public GetAllBooksWithDetailsHandler(IRepositoryManager manager, IMapper mapper)
        {
            _manager = manager;
            _mapper = mapper;
        }

        public async Task<IEnumerable<BookDetailsDto>> Handle(GetAllBooksWithDetailsQuery request, CancellationToken cancellationToken)
        {
            var booksdetails = await _manager.Book.GetAllBooksWithDetailAsync(false);

            return _mapper.Map<IEnumerable<BookDetailsDto>>(booksdetails);
        }
    }
}
