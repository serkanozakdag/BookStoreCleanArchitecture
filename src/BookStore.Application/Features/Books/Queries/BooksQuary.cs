namespace BookStore.Application.Features.Books.Queries
{
    public abstract record BooksQuary 
    {
        public bool TrackChange { get; init; } = false;
    }
}
