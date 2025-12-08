using BookStore.Domain.Entities;

namespace BookStore.Application.Common.Filtering
{
    public static class BookFilteringExtensions
    {
        public static IQueryable<Book> ApplyFilter(this IQueryable<Book> query, decimal maxPrice , decimal minPrice)
        {
            query.Where(b=> b.Price >= minPrice && b.Price <= maxPrice);
            return query;

        }
    }
}
