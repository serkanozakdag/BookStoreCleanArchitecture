using AutoMapper;
using BookStore.Application.DataTransferObjects;
using BookStore.Application.Features.Books.Commands.CreateBook;
using BookStore.Application.Features.Books.Commands.UpdateBook;
using BookStore.Domain.Entities;

public class BookProfile : Profile
{
    public BookProfile()
    {
        CreateMap<Book, BookDto>();
        CreateMap<BookDto, Book>();

        CreateMap<UpdateBookCommand, Book>();
        CreateMap<CreateBookCommand, Book>();

        // Create Command Mappings
        CreateMap<CreateBookCommand, BookDtoForInsertion>();
        CreateMap<BookDtoForInsertion, Book>();
        
        // Update Command Mappings
        CreateMap<UpdateBookCommand, BookDtoForUpdate>();
        CreateMap<Book, BookDtoForUpdate>();
    }
}
