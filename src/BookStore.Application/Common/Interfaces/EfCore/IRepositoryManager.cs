namespace BookStore.Application.Common.Interfaces.EfCore
{
    public interface IRepositoryManager
    {
        IBookRepository Book { get; }
        Task SaveAsync();
    }
}
