using BookStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookStore.Persistence.EF.Config
{
    public class LogConfig : IEntityTypeConfiguration<Log>
    {
        public void Configure(EntityTypeBuilder<Log> builder)
        {
            builder.HasKey(l => l.Id);
            builder.Property(l => l.TimeStamp).IsRequired();
            builder.Property(l => l.Level).HasMaxLength(50);
            builder.Property(l => l.Logger).HasMaxLength(255);
            builder.Property(l => l.Message).HasMaxLength(4000);
            builder.Property(l => l.Exception).HasMaxLength(4000);
        }
    }
}
