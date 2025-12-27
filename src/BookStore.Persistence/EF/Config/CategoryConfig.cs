using BookStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookStore.Persistence.EF.Config
{
    public class CategoryConfig : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.HasData(
                new Category { CategoryId = 1, CategoryName = "Compiture Scince" },
                new Category { CategoryId = 2, CategoryName = "Network" },
                new Category { CategoryId = 3, CategoryName = "Databese Management Systems" }
                );
        }
    }
}
