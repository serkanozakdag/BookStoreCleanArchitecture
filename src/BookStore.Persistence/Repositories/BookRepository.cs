using BookStore.Application.Common.Filtering;
using BookStore.Application.Common.Interfaces.EfCore;
using BookStore.Application.Common.Pagination;
using BookStore.Application.Common.Searching;
using BookStore.Application.Common.Shorting;
using BookStore.Domain.Entities;
using BookStore.Persistence.EF;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Persistence.Repositories
{
    public sealed class BookRepository : RepositoryBase<Book>, IBookRepository
    {
        public BookRepository(RepositoryContext context) : base(context)
        {
        }

        public void CreateOneBook(Book book) => Create(book);
        public void DeleteOneBook(Book book) => Delete(book);

        public async Task<PagedResult<Book>> GetAllBooksAsync(BookFilter bookFilter, bool trackChanges)
        {
            var query = FindAll(trackChanges)
                .ApplySerching(bookFilter.SearchTerm)
                .ApplyFilter(bookFilter.MaxPrice, bookFilter.MinPrice)
                .ApplySorting(bookFilter.OrderBy);

            var paginationBooks = await query
                .ApplyPaginations<Book>(bookFilter.PageNumber, bookFilter.PageSize)
                .ToListAsync();

            return new PagedResult<Book>
            {
                Items = paginationBooks,
                PagedMetaData = new PagedMetaData
                {
                    PageNumber = bookFilter.PageNumber,
                    PageSize = bookFilter.PageSize,
                    TotalCount = await query.CountAsync(),
                    CurrentPage = bookFilter.PageNumber
                }
            };
        }

        public async Task<IEnumerable<Book>> GetAllBooksAsync(bool trackChanges) =>
            await FindAll(trackChanges)
            .OrderBy(b => b.Id)
            .ToListAsync();

        public async Task<IEnumerable<Book>> GetAllBooksWithDetailAsync(bool trackChange)=> 
            await _context
                .Books
                .Include(b => b.Category)
                .OrderBy(b=> b.Id)
                .ToListAsync();

        public async Task<Book?> GetOneBookByIdAsync(int id, bool trackChanges)
        {
            return await FindByCondition(b => b.Id.Equals(id), trackChanges)
                 .SingleOrDefaultAsync();
        }

        public void UpdateOneBook(Book book) => Update(book);
    }
}
