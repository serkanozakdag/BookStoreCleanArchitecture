using BookStore.Application.DataTransferObjects;
using BookStore.Presentation.LinkModels;
using BookStore.Presentation.Models;
using BookStore.Presentation.Services.DataShaping;
using Microsoft.AspNetCore.Http;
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
            var shapedBooks = _dataShaper.ShapeData(booksDto, filelds)
                .Select(s => s.Entity)
                .ToList();

            if (ShouldGenerateLink())
                return ReturnLinkedBooks(booksDto, filelds);

            return new LinkResponse { HasLinks = false, ShapedEntities = shapedBooks };

        }

        private LinkResponse ReturnLinkedBooks(IEnumerable<BookDto> booksDto, string filelds)
        {

            var shapedBooks = _dataShaper.ShapeData(booksDto, filelds)
                .Select(s => s.Entity)
                .ToList();

            for (int index = 0; index < booksDto.Count(); index++)
            {
                var bookLinks = new List<Link>
                {
                    new Link("Href1","Rel1","Method1"),
                    new Link("Href2","Rel2","Method2"),
                    
                };

                shapedBooks[index].Add("Links", bookLinks);

            }

            var booksCollection = new LinkCollectionWrapper<Entity>(shapedBooks);

            return new LinkResponse
            {
                HasLinks = true,
                LinkedEntities = booksCollection
            };
        }

        private bool ShouldGenerateLink()
        {
            var mediaType = (MediaTypeHeaderValue?)_httpContextAccessor?.
                HttpContext?.Items["AcceptHeaderMediaType"];

            return mediaType.SubTypeWithoutSuffix.EndsWith("hateoas", StringComparison.InvariantCultureIgnoreCase);

        }


    }
}
