using System.Dynamic;

namespace BookStore.Presentation.Services.DataShaping
{
    public interface IDataShaper<T>
    {
        public IEnumerable<ExpandoObject> ShapeData(IEnumerable<T> entites, string? fields);
        public ExpandoObject ShapeData(T entity, string? fields);
    }
}
