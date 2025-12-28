namespace BookStore.Application.DataTransferObjects
{
    public record BookDto
    {
        public int Id { get; init; }
        public string Title { get; init; } = string.Empty;
        public decimal Price { get; init; }

    }
}
