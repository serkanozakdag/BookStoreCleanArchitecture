using BookStore.Domain.Entities;

namespace BookStore.Application.DataTransferObjects
{
    public record BookDetailsDto
    {
        public int Id { get; init; }
        public string Title { get; init; } = string.Empty;
        public decimal Price { get; init; }
        public int CategoryId { get; init; }

        public CategoryDto Category { get; init; }
    }
}
