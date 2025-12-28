using BookStore.Application.Common.Exceptions;
using BookStore.Application.Common.Interfaces;
using BookStore.Application.Common.Interfaces.EfCore;
using BookStore.Domain.Entities;
using MediatR;

namespace BookStore.Application.Common.Services
{
    public class CategoryLookupManager : ICategoryLookupService
    {
        private readonly IRepositoryManager _manager;

        public CategoryLookupManager(IRepositoryManager manager)
        {
            _manager = manager;
        }

        public async Task<Category?> GetOneCategoryAndCheckExists(int categoryId, bool trackChanges)
        {
            // check entity 
            var category = await _manager.Category.GetOneCategoryAsync(categoryId, trackChanges);
            if (category is null)
                throw new CategoryNotFoundException(categoryId);
            return category;
            
        }
    }
}
