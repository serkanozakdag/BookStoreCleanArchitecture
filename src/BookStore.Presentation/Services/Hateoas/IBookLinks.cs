using BookStore.Application.DataTransferObjects;
using BookStore.Presentation.LinkModels;
using Microsoft.AspNetCore.Http;

namespace BookStore.Presentation.Services.Hateoas
{
    public interface IBookLinks
    {
      public  LinkResponse TryGenerateLinks(IEnumerable<BookDto> booksDto, string fileld);
    }
}
