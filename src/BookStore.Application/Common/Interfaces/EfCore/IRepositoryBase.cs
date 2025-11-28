using System.Linq.Expressions;

namespace BookStore.Application.Common.Interfaces.EfCore
{
    public interface IRepositoryBase<T>
    {
        // CRUD
        IQueryable<T> FindAll(bool trackChanges);
        IQueryable<T> FindByCondition(Expression<Func<T, bool>> expression, bool trackChanges);
        void Create(T entity);
        void Update(T entity);
        void Delete(T entity);
    }
}
