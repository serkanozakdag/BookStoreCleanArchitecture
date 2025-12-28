using AutoMapper;
using BookStore.Application.Common.Interfaces.EfCore;
using BookStore.Application.DataTransferObjects;
using BookStore.Domain.Entities;
using MediatR;

namespace BookStore.Application.Features.Categories.Queries
{
    public record GetAllCategoriesHandler : IRequestHandler<GetAllCategoriesQuery, IEnumerable<CategoryDto>>
    {
        private readonly IRepositoryManager _manager;
        private readonly IMapper _mapper;

        public GetAllCategoriesHandler(IRepositoryManager manager, IMapper mapper)
        {
            _manager = manager;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CategoryDto>> Handle(GetAllCategoriesQuery request, CancellationToken cancellationToken)
        {
            var categories = await _manager.Category.GetAllCategoriesAsync(false);
            return _mapper.Map<IEnumerable<CategoryDto>>(categories);
            
        }
    }
}
