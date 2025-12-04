using BookStore.Domain.Entities;

namespace BookStore.Application.Common.Interfaces
{
    public interface IBookLookupService
    {
        Task<Book?> GetOneBookAndCheckExists(int id, bool trackChange);


    }
}
