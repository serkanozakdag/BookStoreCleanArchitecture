using BookStore.Application.DataTransferObjects;
using MediatR;

namespace BookStore.Application.Features.Categories.Queries
{
    public record GetOneCategoryByIdQuery : IRequest<CategoryDto>
    {
        public int Id { get; init; }
    }
}
