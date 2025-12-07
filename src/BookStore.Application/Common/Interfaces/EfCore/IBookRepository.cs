using BookStore.Application.Common.Pagination;
using BookStore.Domain.Entities;

namespace BookStore.Application.Common.Interfaces.EfCore
{
    public interface IBookRepository : IRepositoryBase<Book>
    {
        Task<PagedResult<Book>> GetAllBooksAsync(PaginationQuery bookParemeter,bool trackChanges);
        Task<Book?> GetOneBookByIdAsync(int id, bool trackChanges);
        void CreateOneBook(Book book);
        void UpdateOneBook(Book book);
        void DeleteOneBook(Book book);

    }
}
