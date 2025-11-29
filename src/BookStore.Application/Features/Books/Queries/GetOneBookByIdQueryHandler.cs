using AutoMapper;
using BookStore.Application.Common.Exceptions;
using BookStore.Application.Common.Interfaces.EfCore;
using BookStore.Application.DataTransferObjects;
using MediatR;

namespace BookStore.Application.Features.Books.Queries
{
    public class GetOneBookByIdQueryHandler : IRequestHandler<GetOneBookByIdQuery, BookDto?>
    {
        private readonly IRepositoryManager _manager;
        private readonly IMapper _mapper;

        public GetOneBookByIdQueryHandler(IRepositoryManager manager, IMapper mapper)
        {
            _manager = manager;
            _mapper = mapper;
        }

        public async Task<BookDto?> Handle(GetOneBookByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _manager.Book.GetOneBookByIdAsync(request.Id, request.TrackChange);

            if (entity is null)
                throw new BookNotFoundException(request.Id);

            return _mapper.Map<BookDto?>(entity);

        }
    }
}
