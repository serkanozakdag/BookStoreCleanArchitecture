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
        private readonly LinkGenerator _linkGenerator;


        public BookLinks(IDataShaper<BookDto> dataShapper, IHttpContextAccessor httpContextAccessor, LinkGenerator linkGenerator)
        {
            _dataShaper = dataShapper;
            _httpContextAccessor = httpContextAccessor;
            _linkGenerator = linkGenerator;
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
                Href = _linkGenerator.GetUriByName(_httpContextAccessor.HttpContext, "GetAllBooksAsync", new { pageNumber = 1, pageSize = 10 }),
                Rel = "SELF-BOOKS",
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
                    Href = _linkGenerator.GetUriByName(_httpContextAccessor.HttpContext,"GetOneBookAsync", new{ id = bookDto.Id}),
                    Rel = "SELF-BOOK" ,
                    Method="GET"
                },
                new Link
                {
                    Href = _linkGenerator.GetUriByName(_httpContextAccessor.HttpContext,"CreateOneBookAsync"),
                    Rel = "CREATE-BOOK" ,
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
