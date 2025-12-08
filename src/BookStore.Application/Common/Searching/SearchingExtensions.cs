using BookStore.Domain.Entities;

namespace BookStore.Application.Common.Searching
{
    public static class SearchingExtensions
    {
        public static IQueryable<Book> ApplySerching(this IQueryable<Book> query, string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return query;

            return query.Where(b => b.Title
                .ToLower()
                .Contains(searchTerm.ToLower().Trim()));

        }

    }
}
