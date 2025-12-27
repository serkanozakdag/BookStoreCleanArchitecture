namespace BookStore.Application.Common.Exceptions
{
    public sealed class BookNotFoundException : NotFoundException
    {
        public BookNotFoundException(int id) : base($"Book with ID: {id} was not found.")
        {
        }
    }
}
