using BookStore.Application.Common.Interfaces.EfCore;
using BookStore.Application.Common.Pagination;
using BookStore.Domain.Entities;
using BookStore.Persistence.EF;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Persistence.Repositories
{
    public class BookRepository : RepositoryBase<Book>, IBookRepository
    {
        public BookRepository(RepositoryContext context) : base(context)
        {
        }

        public void CreateOneBook(Book book) => Create(book);
        public void DeleteOneBook(Book book) => Delete(book);

        public async Task<IEnumerable<Book>> GetAllBooksAsync(PaginationQuery bookParemeter,bool trackChanges)
        {
            return await FindAll(trackChanges)
                .ApplyPaginations<Book>(bookParemeter.PageNumber,bookParemeter.PageSize)
                .OrderBy(b => b.Id)
                .ToListAsync();
        }

        public async Task<Book?> GetOneBookByIdAsync(int id, bool trackChanges)
        {
            return await FindByCondition(b => b.Id.Equals(id), trackChanges)
                 .SingleOrDefaultAsync();
        }

        public void UpdateOneBook(Book book) => Update(book);
    }
}
