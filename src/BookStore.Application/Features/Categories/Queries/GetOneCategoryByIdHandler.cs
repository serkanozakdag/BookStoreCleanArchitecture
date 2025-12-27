using BookStore.Application.Common.Exceptions;
using BookStore.Application.Common.Interfaces.EfCore;
using BookStore.Domain.Entities;
using MediatR;

namespace BookStore.Application.Features.Categories.Queries
{
    public record GetOneCategoryByIdHandler : IRequestHandler<GetOneCategoryByIdQuery, Category>
    {
        private readonly IRepositoryManager _manager;

        public GetOneCategoryByIdHandler(IRepositoryManager manager)
        {
            _manager = manager;
        }

        public async Task<Category> Handle(GetOneCategoryByIdQuery request, CancellationToken cancellationToken)
        {
            var category = await _manager.Category.GetOneCategoryAsync(request.Id, false);
            if (category is null)
                throw new CategoryNotFoundException(request.Id);
            return category;
        }
    }
}
