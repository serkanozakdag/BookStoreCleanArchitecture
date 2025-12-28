using BookStore.Presentation.LinkModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace BookStore.Presentation.Controllers
{
    [ApiController]
    [Route("api")]
    public class RootController : ControllerBase
    {
        private readonly LinkGenerator _linkGenerator;

        public RootController(LinkGenerator linkGenerator)
        {
            _linkGenerator = linkGenerator;
        }
        [HttpGet(Name = "GetRootAsync")]
        public async Task<IActionResult> GetRootAsync([FromHeader(Name = "Accept")] string mediaType)
        {
            if (string.IsNullOrWhiteSpace(mediaType) || !mediaType.Contains("application/vnd.bookstore.apiroot", StringComparison.Ordinal))
                return NoContent();

            var baseUrl = _linkGenerator.GetUriByName(HttpContext, nameof(BooksController.GetAllBooksAsync), null);
            var baseUrlCategory = _linkGenerator.GetUriByName(HttpContext, nameof(CategoriesController.GetAllCategoriesAsync),null);
            var rootResponse = new RootResponse();

            rootResponse.Links.Add(new Link
            {
                Href = _linkGenerator.GetUriByName(HttpContext, nameof(GetRootAsync), null),
                Rel = "self (requires Accept: application/vnd.bookstore.apiroot+json)",
                Method = "GET"

            });
            rootResponse.Links.Add(new Link
            {
                Href = _linkGenerator.GetUriByName(HttpContext, nameof(BooksController.GetBooksOptions)),
                Rel = "books-options",
                Method = "OPTIONS"
            });
            rootResponse.Links.Add(new Link
            {
                Href = baseUrl,
                Rel = "books-head",
                Method = "HEAD"
            });
            rootResponse.Links.Add(new Link
            {
                Href = baseUrl + "?pageNumber={pageNumber}&pageSize={pageSize}",
                Rel = "books-list",
                Method = "GET"
            });
            rootResponse.Links.Add(new Link
            {
                Href = baseUrl + "/{id}",
                Rel = "book",
                Method = "GET"
            });
            rootResponse.Links.Add(new Link
            {
                Href = baseUrlCategory + "/{id}",
                Rel = "category",
                Method = "GET"
            });
            rootResponse.Links.Add(new Link
            {
                Href = baseUrlCategory,
                Rel = "categories-list",
                Method = "GET"
            });
            rootResponse.Links.Add(new Link
            {
                Href = _linkGenerator.GetUriByName(HttpContext, nameof(BooksController.CreateOneBookAsync), null),
                Rel = "books-create",
                Method = "POST"
            });
            rootResponse.Links.Add(new Link
            {
                Href = baseUrl + "/{id}",
                Rel = "books-update",
                Method = "PUT"
            });
            rootResponse.Links.Add(new Link
            {
                Href = baseUrl + "/{id}",
                Rel = "books-delete",
                Method = "DEL"
            });
            rootResponse.Links.Add(new Link
            {
                Href = baseUrl + "/{id}",
                Rel = "books-partial-update",
                Method = "PATH"
            });




            return Ok(rootResponse);


        }
    }
}
