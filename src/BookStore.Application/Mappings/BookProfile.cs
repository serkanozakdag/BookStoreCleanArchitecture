using AutoMapper;
using BookStore.Application.Common.Filtering;
using BookStore.Application.Common.Pagination;
using BookStore.Application.DataTransferObjects;
using BookStore.Application.Features.Books.Commands.CreateBook;
using BookStore.Application.Features.Books.Commands.UpdateBook;
using BookStore.Application.Features.Books.Queries;
using BookStore.Domain.Entities;

public class BookProfile : Profile
{
    public BookProfile()
    {
        // Query Mapping
        CreateMap<Book, BookDto>();
        CreateMap<BookDto, Book>();
        CreateMap<Book, BookDetailsDto>();
        CreateMap<Category, CategoryDto>();

        // Update Command Mapping
        CreateMap<UpdateBookCommand, Book>();

        // Create Command Mappings
        CreateMap<CreateBookCommand, BookDto>();
        CreateMap<CreateBookCommand,Book >();

        CreateMap<PagedResult<Book>, PagedResult<BookDto>>();

        CreateMap<GetAllBooksQuery, BookFilter>();

    }
}
