using BookStore.Application.Features.Books.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Presentation.Controllers
{
    //[ApiVersion("2.0",Deprecated =true)]
    [ApiController]
    [Route("api/books")]

    public class BooksV2Controller : ControllerBase
    {

        private readonly IMediator _mediator;

        public BooksV2Controller(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllBooksAsync()
        {
            var books = await _mediator.
                Send(new GetAllBooksQueryV2 { TrackChange = false });
            var booksV2 = books.Select(b => new
            {
                Id = b.Id,
                Title = b.Title
            });
            return Ok(booksV2);
        }
    }
}
