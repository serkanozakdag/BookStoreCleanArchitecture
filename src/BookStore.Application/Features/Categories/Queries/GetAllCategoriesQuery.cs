using BookStore.Application.DataTransferObjects;
using MediatR;

namespace BookStore.Application.Features.Categories.Queries
{
    public record GetAllCategoriesQuery : IRequest<IEnumerable<CategoryDto>>
    {

    }
}
