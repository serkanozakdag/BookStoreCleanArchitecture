using BookStore.Application.Common.Pagination;

namespace BookStore.Application.Common.Filtering
{
    public record BookFilter : PaginationQuery
    {
        public decimal MinPrice { get; init; }
        public decimal MaxPrice { get; init; }
        public string? SearchTerm { get; set; }

        public bool ValidatePriceRange => MaxPrice > MinPrice;
    }
}
