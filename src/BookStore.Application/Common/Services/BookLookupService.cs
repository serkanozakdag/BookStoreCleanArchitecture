using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookStore.Application.Common.Exceptions;
using BookStore.Application.Common.Interfaces;
using BookStore.Application.Common.Interfaces.EfCore;
using BookStore.Domain.Entities;

namespace BookStore.Application.Common.Services
{
    public  class BookLookupService : IBookLookupService
    {
        private readonly IRepositoryManager _manager;

        public BookLookupService(IRepositoryManager manager)
        {
            _manager = manager;
        }

        public async Task<Book?> GetOneBookAndCheckExists(int id, bool trackChange)
        {
            // check entity 
            var entity = await _manager.Book.GetOneBookByIdAsync(id ,trackChange);
            if (entity is null)
                throw new BookNotFoundException(id);
            
            return entity;
        }
    }
}
