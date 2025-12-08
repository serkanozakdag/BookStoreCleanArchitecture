using BookStore.Application.Common.Filtering;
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

        public async Task<PagedResult<Book>> GetAllBooksAsync(BookFilter bookFilter, bool trackChanges)
        {
            var query = FindByCondition(b=> 
            ((b.Price >= bookFilter.MinPrice) && 
            (b.Price<= bookFilter.MaxPrice)),trackChanges); //FindAll(trackChanges);
            
            var paginationBooks = await query
                .ApplyPaginations<Book>(bookFilter.PageNumber, bookFilter.PageSize)
                .OrderBy(b => b.Id)
                .ToListAsync();
            
            return new PagedResult<Book>
            {
                Items = paginationBooks,
                PagedMetaData = new PagedMetaData
                {
                    PageNumber  = bookFilter.PageNumber,
                    PageSize    = bookFilter.PageSize,
                    TotalCount  = query.Count(),
                    CurrentPage = bookFilter.PageNumber
                }
            };
        }

        public async Task<Book?> GetOneBookByIdAsync(int id, bool trackChanges)
        {
            return await FindByCondition(b => b.Id.Equals(id), trackChanges)
                 .SingleOrDefaultAsync();
        }

        public void UpdateOneBook(Book book) => Update(book);
    }
}
