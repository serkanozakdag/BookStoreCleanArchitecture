namespace BookStore.Application.Common.Pagination
{
    public class PagedResult<T>
    {
        public IEnumerable<T> Items { get; init; } = [];
        public PagedMetaData? PagedMetaData { get; set; }

    }
}
