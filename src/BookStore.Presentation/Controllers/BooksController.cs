using System.Text.Json;
using BookStore.Application.Features.Books.Commands.CreateBook;
using BookStore.Application.Features.Books.Commands.DeleteBook;
using BookStore.Application.Features.Books.Commands.UpdateBook;
using BookStore.Application.Features.Books.Commands.UpdatePatchBook;
using BookStore.Application.Features.Books.Queries;
using BookStore.Domain.Entities;
using BookStore.Presentation.ActionFilters;
using BookStore.Presentation.Services.Hateoas;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Presentation.ActionFilters;

namespace BookStore.Presentation.Controllers
{
    //[ApiVersion("1.0")]
    [ServiceFilter(typeof(LogFilterAttribute))]
    [ApiController]
    [Route("api/books")]
    public class BooksController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IBookLinks _bookLinks;

        public BooksController(IMediator mediator, IBookLinks bookLinks)
        {
            _mediator = mediator;
            _bookLinks = bookLinks;
        }
        [Authorize]
        [HttpHead]
        [ServiceFilter(typeof(ValidateMediaTypeAttirubute))]
        [HttpGet(Name = "GetAllBooksAsync")]

        public async Task<IActionResult> GetAllBooksAsync([FromQuery] GetAllBooksQuery booksQuery)
        {

            var fixedQuery = booksQuery with { TrackChange = false };
            var pagedResult = await _mediator.Send(fixedQuery);
            var linkResponse = _bookLinks.TryGenerateLinks(pagedResult.Items, booksQuery.Fields);

            Response.Headers?.Add("X-Pagination", JsonSerializer.Serialize(pagedResult.PagedMetaData));

            return linkResponse.HasLinks ?
                Ok(linkResponse.LinkedEntities) :
                Ok(linkResponse.ShapedEntities);
        }
        [Authorize]
        [HttpGet("details")]
        public async Task<IActionResult> GetAllBooksWithDetail()
        {
            var booksDetail = await _mediator.Send(new GetAllBooksWithDetailsQuery());
            return Ok(booksDetail);
        }

        [Authorize]
        [HttpGet("{id:int}", Name = "GetOneBookAsync")]
        public async Task<IActionResult> GetOneBookAsync([FromRoute(Name = "id")] int id)
        {
            var book = await _mediator
                .Send(new GetOneBookByIdQuery { Id = id, TrackChange = false });

            if (book is null)
                return NotFound(); //404

            return Ok(book);

        }

        [Authorize(Roles = "Editor,Admin")]
        [HttpPost(Name = "CreateOneBookAsync")]
        public async Task<IActionResult> CreateOneBookAsync([FromBody] CreateBookCommand bookCommand)
        {
            if (bookCommand is null)
                return BadRequest(); // 400 

            var bookDto = await _mediator.Send(bookCommand);

            return StatusCode(201, bookDto);
        }

        [Authorize(Roles = "Editor,Admin")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateOneBookAsync([FromRoute(Name = "id")] int id,
           [FromBody] UpdateBookCommand bookCommand)
        {
            if (bookCommand is null)
                return BadRequest(); // 400 

            var fixedCommand = bookCommand with { Id = id };
            await _mediator.Send(fixedCommand);

            return NoContent(); // 204

        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteOneBookAsync([FromRoute(Name = "id")] int id)
        {
            await _mediator.Send(new DeleteBookCommand(id));
            return NoContent();
        }

        [Authorize(Roles = "Editor,Admin")]
        [HttpPatch("{id:int}")]
        public async Task<IActionResult> PartiallyUpdateOneBookAsync([FromRoute(Name = "id")] int id,
            [FromBody] JsonPatchDocument<Book?> bookPatch)
        {
            if (bookPatch is null)
                return BadRequest(); // 400

            await _mediator.Send(new UpdatePatchBookCommand
            {
                Id = id,
                BookPatch = bookPatch,
                TrackChange = false
            });

            return NoContent(); // 204
        }

        [HttpOptions(Name = "GetBooksOptions")]
        public IActionResult GetBooksOptions()
        {
            Response.Headers.Add("Allow", "GET,PUT,POST,PATCH,DELETE,HEAD,OPTIONS");
            return Ok();
        }

        // Client IP ve Host forwarding testi için
        [HttpGet("debug/headers")]
        public IActionResult DebugHeaders()
        {
            return Ok(new
            {
                RemoteIp = HttpContext.Connection.RemoteIpAddress?.ToString(),
                XForwardedFor = HttpContext.Request.Headers["X-Forwarded-For"].ToString(),
                XForwardedProto = HttpContext.Request.Headers["X-Forwarded-Proto"].ToString(),
                Host = HttpContext.Request.Host.ToString(),
                Scheme = HttpContext.Request.Scheme
            });
        }
    }
}
