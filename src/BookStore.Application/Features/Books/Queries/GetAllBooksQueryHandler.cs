using AutoMapper;
using BookStore.Application.Common.Interfaces.EfCore;
using BookStore.Application.DataTransferObjects;
using BookStore.Domain.Entities;
using MediatR;

namespace BookStore.Application.Features.Books.Queries
{
    public class GetAllBooksQueryHandler : IRequestHandler<GetAllBooksQuery, IEnumerable<BookDto?>>
    {
        private readonly IRepositoryManager _manager;
        private readonly IMapper _mapper;

        public GetAllBooksQueryHandler(IRepositoryManager manager, IMapper mapper)
        {
            _manager = manager;
            _mapper = mapper;
        }

        public async Task<IEnumerable<BookDto?>> Handle(GetAllBooksQuery request, CancellationToken cancellationToken)
        {
            var entities = await _manager.Book.GetAllBooksAsync(request,request.TrackChange);
            return _mapper.Map<IEnumerable<BookDto?>>(entities);

        }
    }
}
