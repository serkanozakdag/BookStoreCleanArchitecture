using BookStore.Application.Features.Books.Commands;
using BookStore.Application.Features.Books.Commands.CreateBook;
using BookStore.Application.Features.Books.Commands.DeleteBook;
using BookStore.Application.Features.Books.Commands.UpdateBook;
using BookStore.Application.Features.Books.Commands.UpdatePatchBook;
using BookStore.Application.Features.Books.Queries;
using BookStore.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Presentation.Controllers
{
    [ApiController]
    [Route("api/books")]
    public class BooksController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BooksController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllBooks()
        {
            var books = await _mediator.Send(new GetAllBooksQuery { TrackChange = false });
            return Ok(books);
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

            var bookValidate = await _mediator.Send(bookCommand);

            TryValidateModel(bookValidate);

            if (!ModelState.IsValid)
                return UnprocessableEntity(ModelState); // 422


            return StatusCode(201);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateOneBook([FromRoute(Name = "id")] int id,
           [FromBody] UpdateBookCommand bookCommand)
        {
            //var fixedCommand = bookCommand with { Id = id };

            if (bookCommand is null)
                return BadRequest(); // 400 

            var bookValidate = await _mediator.Send(bookCommand);
            TryValidateModel(bookValidate);

            if (!ModelState.IsValid)
                return UnprocessableEntity(ModelState); // 422

            return NoContent(); // 204

        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteOneBook([FromRoute(Name = "id")] int id)
        {
            await _mediator.Send(new DeleteBookCommand(id));
            return NoContent();
        }

        [HttpPatch("{id:int}")]
        public async Task<IActionResult> PartiallyUpdateOneBook([FromRoute(Name = "id")] int id, [FromBody] JsonPatchDocument<Book?> bookPatch)
        {
            var bookValidate = await _mediator.Send(new UpdatePatchBookCommand { Id = id, BookPatch = bookPatch, TrackChange = false });

            TryValidateModel(bookValidate);

            if (!ModelState.IsValid)
                return UnprocessableEntity(ModelState); // 422

            return NoContent(); // 204
        }
    }
}
