using BookStore.Domain.Entities;

namespace BookStore.Application.Common.Interfaces
{
    public interface ICategoryLookupService
    {
        Task<Category?> GetOneCategoryAndCheckExists(int categoryId,bool trackChanges);
    }
}
