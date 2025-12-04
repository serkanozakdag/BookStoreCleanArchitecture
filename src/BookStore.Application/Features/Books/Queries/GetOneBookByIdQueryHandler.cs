using AutoMapper;
using BookStore.Application.Common.Interfaces;
using BookStore.Application.DataTransferObjects;
using MediatR;

namespace BookStore.Application.Features.Books.Queries
{
    public class GetOneBookByIdQueryHandler : IRequestHandler<GetOneBookByIdQuery, BookDto?>
    {
        private readonly IMapper _mapper;
        private readonly IBookLookupService _lookup;

        public GetOneBookByIdQueryHandler(IMapper mapper, IBookLookupService lookup)
        {

            _mapper = mapper;
            _lookup = lookup;
        }

        public async Task<BookDto?> Handle(GetOneBookByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _lookup.GetOneBookAndCheckExists(request.Id, request.TrackChange);

            return _mapper.Map<BookDto?>(entity);

        }
    }
}
