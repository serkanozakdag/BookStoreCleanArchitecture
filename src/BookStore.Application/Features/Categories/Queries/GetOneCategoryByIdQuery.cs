using BookStore.Domain.Entities;
using MediatR;

namespace BookStore.Application.Features.Categories.Queries
{
    public record GetOneCategoryByIdQuery :IRequest<Category>
    {
        public int Id { get; init; }
    }
}
