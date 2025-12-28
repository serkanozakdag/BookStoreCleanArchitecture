using AutoMapper;
using BookStore.Application.Common.Interfaces;
using BookStore.Application.DataTransferObjects;
using MediatR;

namespace BookStore.Application.Features.Categories.Queries
{
    public record GetOneCategoryByIdHandler : IRequestHandler<GetOneCategoryByIdQuery, CategoryDto>
    {
        private readonly ICategoryLookupService _lookup;
        private readonly IMapper _mapper;

        public GetOneCategoryByIdHandler(ICategoryLookupService lookup, IMapper mapper)
        {
            _lookup = lookup;
            _mapper = mapper;
        }

        public async Task<CategoryDto> Handle(GetOneCategoryByIdQuery request, CancellationToken cancellationToken)
        {
            var category = await _lookup.GetOneCategoryAndCheckExists(request.Id, false);
            return _mapper.Map<CategoryDto>(category);
        }

    }
}
