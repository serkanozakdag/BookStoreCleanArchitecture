namespace BookStore.Application.Common.Exceptions
{
    public sealed class CategoryNotFoundException : NotFoundException
    {
        public CategoryNotFoundException(int id) : base($"Category with ID: {id} was not found.")
        {
        }
    }
}
