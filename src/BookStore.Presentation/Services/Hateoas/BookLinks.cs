using BookStore.Application.DataTransferObjects;
using BookStore.Presentation.LinkModels;
using BookStore.Presentation.Models;
using BookStore.Presentation.Services.DataShaping;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Net.Http.Headers;

namespace BookStore.Presentation.Services.Hateoas
{
    public class BookLinks : IBookLinks
    {
        private readonly IDataShaper<BookDto> _dataShaper;
        private readonly IHttpContextAccessor? _httpContextAccessor;


        public BookLinks(IDataShaper<BookDto> dataShapper, IHttpContextAccessor httpContextAccessor)
        {
            _dataShaper = dataShapper;
            _httpContextAccessor = httpContextAccessor;

        }

        public LinkResponse TryGenerateLinks(IEnumerable<BookDto> booksDto, string filelds)
        {
            if (ShouldGenerateLink())
                return ReturnLinkedBooksDto(booksDto, filelds);

            var shapedBooksDto = _dataShaper.ShapeData(booksDto, filelds)
                .Select(s => s.Entity)
                .ToList();

            return new LinkResponse { HasLinks = false, ShapedEntities = shapedBooksDto };

        }

        private LinkResponse ReturnLinkedBooksDto(IEnumerable<BookDto> booksDto, string filelds)
        {

            var shapedBooks = _dataShaper.ShapeData(booksDto, filelds)
                .Select(s => s.Entity)
                .ToList();

            for (int index = 0; index < booksDto.Count(); index++)
            {
                var bookLinks = CreateForBookDtoLink(booksDto.ToList()[index], filelds);

                shapedBooks[index].Add("Links", bookLinks);

            }

            var bookcollectionWrapper = new LinkCollectionWrapper<Entity>(shapedBooks);

            CreateForBookDtoLink(bookcollectionWrapper, filelds); //referans parametre olarak geçildiği için CreateForBookDtoLink metodunun içinde setleneck

            return new LinkResponse
            {
                HasLinks = true,
                LinkedEntities = bookcollectionWrapper
            };
        }

        private LinkCollectionWrapper<Entity> CreateForBookDtoLink(LinkCollectionWrapper<Entity> bookcollectionWrapper, string filelds)
        {
            bookcollectionWrapper.Links.Add(new Link
            {
                Href = $"/api/{_httpContextAccessor.HttpContext.GetRouteData().Values["controller"].ToString().ToLower()}",
                Rel = "SELF",
                Method = "GET"

            });
            return bookcollectionWrapper;
        }
        private List<Link> CreateForBookDtoLink(BookDto bookDto, string filelds)
        {

            var bookDtolink = new List<Link>
            {
                new Link
                {
                    Href = $"/api/{_httpContextAccessor.HttpContext.GetRouteData().Values["controller"].ToString().ToLower()}/{bookDto.Id}",
                    Rel = "SELF" ,
                    Method="GET"
                },
                new Link
                {
                    Href = $"/api/{_httpContextAccessor.HttpContext.GetRouteData().Values["controller"].ToString().ToLower()}" ,
                    Rel = "CREATE" ,
                    Method="POST"
                },

            };
            return bookDtolink;
        }

        private bool ShouldGenerateLink()
        {
            var mediaType = (MediaTypeHeaderValue?)_httpContextAccessor?.
                HttpContext?.Items["AcceptHeaderMediaType"];

            return mediaType.SubTypeWithoutSuffix.EndsWith("hateoas", StringComparison.InvariantCultureIgnoreCase);

        }

    }
}
