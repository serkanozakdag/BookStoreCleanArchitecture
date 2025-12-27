using System.Linq.Dynamic.Core;
using BookStore.Application.Common.Interfaces.EfCore;
using BookStore.Domain.Entities;
using BookStore.Persistence.EF;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Persistence.Repositories
{
    public class CategoryRepository : RepositoryBase<Category>, ICategoryRepository
    {
        public CategoryRepository(RepositoryContext context) : base(context)
        {
        }

        public void CreateOneCategory(Category category) => Create(category);

        public void DeleteOneCategory(Category category)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Category>> GetAllCategoriesAsync(bool trackChanges) =>
            await FindAll(trackChanges)
                .OrderBy(c => c.CategoryName)
                .ToListAsync();

        public async Task<Category> GetOneCategoryAsync(int id, bool trackChanges) =>

         await FindByCondition(c => c.CategoryId.Equals(id), trackChanges)
                .SingleOrDefaultAsync();

        public void UpdateOneCategory(Category category)
        {
            throw new NotImplementedException();
        }
    }
}
