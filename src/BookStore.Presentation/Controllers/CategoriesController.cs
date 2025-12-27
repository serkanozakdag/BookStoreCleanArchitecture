using BookStore.Application.Features.Categories.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Presentation.Controllers
{
    [ApiController]
    [Route("api/categories")]
    public class CategoriesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CategoriesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCategories()
        {
            return Ok(await _mediator
                .Send(new GetAllCategoriesQuery()));
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetOneCategory([FromRoute(Name ="id")] int id)
        {   
            var category = await _mediator.Send(new GetOneCategoryByIdQuery { Id=id});
            return Ok(category);
        }
    }
}
