using System.Text.Json;
using BookStore.Application.DataTransferObjects;
using BookStore.Application.Features.Books.Commands.CreateBook;
using BookStore.Application.Features.Books.Commands.DeleteBook;
using BookStore.Application.Features.Books.Commands.UpdateBook;
using BookStore.Application.Features.Books.Commands.UpdatePatchBook;
using BookStore.Application.Features.Books.Queries;
using BookStore.Domain.Entities;
using BookStore.Presentation.Services.DataShaping;
using MediatR;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Presentation.ActionFilters;

namespace BookStore.Presentation.Controllers
{
    [ServiceFilter(typeof(LogFilterAttribute))]
    [ApiController]
    [Route("api/books")]
    public class BooksController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IDataShaper<BookDto> _shaper;

        public BooksController(IMediator mediator, IDataShaper<BookDto> shaper)
        {
            _mediator = mediator;
            _shaper = shaper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllBooks([FromQuery] GetAllBooksQuery booksQuery)
        {
            var fixedQuery = booksQuery with { TrackChange = false };
            var pagedResult = await _mediator.Send(fixedQuery);
            var shapedEntity = _shaper.ShapeData(pagedResult.Items, booksQuery.Fields);

            Response.Headers.Add("X-Pagination", JsonSerializer.Serialize(pagedResult.PagedMetaData));

            return Ok(shapedEntity);
        }


        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetOneBook([FromRoute(Name = "id")] int id)
        {
            var book = await _mediator
                .Send(new GetOneBookByIdQuery { Id = id, TrackChange = false });

            if (book is null)
                return NotFound(); //404

            return Ok(book);

        }


        [HttpPost]
        public async Task<IActionResult> CreateOneBook([FromBody] CreateBookCommand bookCommand)
        {
            if (bookCommand is null)
                return BadRequest(); // 400 

            var bookDto = await _mediator.Send(bookCommand);

            return StatusCode(201, bookDto);
        }


        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateOneBook([FromRoute(Name = "id")] int id,
           [FromBody] UpdateBookCommand bookCommand)
        {
            if (bookCommand is null)
                return BadRequest(); // 400 

            var fixedCommand = bookCommand with { Id = id };
            await _mediator.Send(fixedCommand);

            return NoContent(); // 204

        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteOneBook([FromRoute(Name = "id")] int id)
        {
            await _mediator.Send(new DeleteBookCommand(id));
            return NoContent();
        }


        [HttpPatch("{id:int}")]
        public async Task<IActionResult> PartiallyUpdateOneBook([FromRoute(Name = "id")] int id,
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
    }
}
