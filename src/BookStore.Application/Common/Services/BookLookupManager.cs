using BookStore.Application.Common.Exceptions;
using BookStore.Application.Common.Interfaces;
using BookStore.Application.Common.Interfaces.EfCore;
using BookStore.Domain.Entities;

namespace BookStore.Application.Common.Services
{
    public class BookLookupManager : IBookLookupService
    {
        private readonly IRepositoryManager _manager;

        public BookLookupManager(IRepositoryManager manager)
        {
            _manager = manager;
        }

        public async Task<Book?> GetOneBookAndCheckExists(int id, bool trackChange)
        {
            // check entity 
            var entity = await _manager.Book.GetOneBookByIdAsync(id, trackChange);
            if (entity is null)
                throw new BookNotFoundException(id);

            return entity;
        }
    }
}
