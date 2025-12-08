using BookStore.Application.Common.Pagination;
using BookStore.Application.Common.Shorting;

namespace BookStore.Application.Common.Filtering
{
    public record BookFilter : PaginationQuery
    {

        public decimal MinPrice { get; init; }
        public decimal MaxPrice { get; init; }
        public string? SearchTerm { get; set; }
        public string? OrderBy { get; set; }
       

        public bool ValidatePriceRange => MaxPrice > MinPrice;
    }
}
