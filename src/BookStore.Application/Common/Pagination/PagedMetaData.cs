namespace BookStore.Application.Common.Pagination
{
    public class PagedMetaData
    {
        public int PageNumber { get; init; }
        public int PageSize { get; init; }
        public int TotalCount { get; init; }
        public int CurrentPage { get; set; }
        public bool HasPrevious => CurrentPage > 1;
        public bool HasPage => CurrentPage < TotalPages;
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);

    }
}
