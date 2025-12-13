using System.Dynamic;
using BookStore.Presentation.Models;

namespace BookStore.Presentation.Services.DataShaping
{
    public interface IDataShaper<T>
    {
        public IEnumerable<ShapedEntity> ShapeData(IEnumerable<T> entites, string? fields);
        public ShapedEntity ShapeData(T entity, string? fields);
    }
}
