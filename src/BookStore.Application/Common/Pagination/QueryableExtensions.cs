namespace BookStore.Application.Common.Pagination
{
    public static class QueryableExtensions
    {
        public static IQueryable<T> ApplyPaginations<T>(this IQueryable<T> query, int pageNumber, int pageSize)
        {
           return query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize);

        }
    }
}
