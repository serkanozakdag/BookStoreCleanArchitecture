using BookStore.Application.Common.Filtering;
using BookStore.Application.Common.Pagination;
using BookStore.Domain.Entities;

namespace BookStore.Application.Common.Interfaces.EfCore
{
    public interface IBookRepository : IRepositoryBase<Book>
    {
        Task<PagedResult<Book>> GetAllBooksAsync(BookFilter bookFilter, bool trackChanges);
        Task<IEnumerable<Book>> GetAllBooksAsync(bool trackChanges);
        Task<Book?> GetOneBookByIdAsync(int id, bool trackChanges);
        void CreateOneBook(Book book);
        void UpdateOneBook(Book book);
        void DeleteOneBook(Book book);
        Task<IEnumerable<Book>> GetAllBooksWithDetailAsync(bool trackChange);

    }
}
