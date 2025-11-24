using BookStore.Application.Interfaces;
using BookStore.Domain.Entities;
using BookStore.Persistence.EF;

namespace BookStore.Persistence.Repositories
{
    public class BookRepository : RepositoryBase<Book>, IBookRepository
    {
        protected BookRepository(RepositoryContext context) : base(context)
        {
        }

        public void CreateOneBook(Book book) => Create(book);
        public void DeleteOneBook(Book book) => Delete(book);
        public IQueryable<Book> GetAllBooks(bool trackChanges) =>
            FindAll(trackChanges)
            .OrderBy(b => b.Id);
        public Book? GetOneBookById(int id, bool trackChanges) =>
            FindByCondition(b => b.Id.Equals(id), trackChanges)
            .SingleOrDefault();
        public void UpdateOneBook(Book book) => Update(book);
    }
}
