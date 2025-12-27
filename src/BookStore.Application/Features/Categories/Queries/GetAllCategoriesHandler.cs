using BookStore.Application.Common.Interfaces.EfCore;
using BookStore.Domain.Entities;
using MediatR;

namespace BookStore.Application.Features.Categories.Queries
{
    public record GetAllCategoriesHandler : IRequestHandler<GetAllCategoriesQuery, IEnumerable<Category>>
    {
        private readonly IRepositoryManager _manager;

        public GetAllCategoriesHandler(IRepositoryManager manager)
        {
            _manager = manager;
        }

        public async Task<IEnumerable<Category>> Handle(GetAllCategoriesQuery request, CancellationToken cancellationToken)
        {
            return await _manager.Category.GetAllCategoriesAsync(false);
            
        }
    }
}
