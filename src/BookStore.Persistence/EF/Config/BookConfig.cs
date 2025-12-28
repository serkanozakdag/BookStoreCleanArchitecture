using BookStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookStore.Persistence.EF.Config
{
    public class BookConfig : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.HasData(
                 new Book { Id = 1, CategoryId = 1, Title = "Book-1",  Price = 75 },
                 new Book { Id = 2, CategoryId = 1, Title = "Book-2",  Price = 175 },
                 new Book { Id = 3, CategoryId = 1, Title = "Book-3",  Price = 375 },
                 new Book { Id = 4, CategoryId = 2, Title = "Book-4",  Price = 225 },
                 new Book { Id = 5, CategoryId = 3, Title = "Book-5",  Price = 375 },
                 new Book { Id = 6, CategoryId = 2, Title = "Book-6",  Price = 520 },
                 new Book { Id = 7, CategoryId = 1, Title = "Book-7",  Price = 25 },
                 new Book { Id = 8, CategoryId = 3, Title = "Book-8",  Price = 43 },
                 new Book { Id = 9, CategoryId = 2, Title = "Book-9",  Price = 95 },
                 new Book { Id = 10,CategoryId = 1, Title = "Book-10", Price = 472 },
                 new Book { Id = 11,CategoryId = 3, Title = "Book-11", Price = 650 },
                 new Book { Id = 12,CategoryId = 2, Title = "Book-12", Price = 728 }
             );
        }
    }
}
