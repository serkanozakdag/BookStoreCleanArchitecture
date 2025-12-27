using BookStore.Domain.Entities;
using MediatR;

namespace BookStore.Application.Features.Categories.Queries
{
    public record GetAllCategoriesQuery : IRequest<IEnumerable<Category>>
    {

    }
}
