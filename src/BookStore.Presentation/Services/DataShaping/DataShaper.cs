using System.Reflection;
using BookStore.Presentation.Models;

namespace BookStore.Presentation.Services.DataShaping
{
    public class DataShaper<T> : IDataShaper<T>
        where T : class
    {
        PropertyInfo[] Properties;
        public DataShaper()
        {
            Properties = typeof(T).GetProperties();
        }
        public IEnumerable<ShapedEntity> ShapeData(IEnumerable<T> entities, string? fields)
        {
            var requaredProperties = GetRequerdProperties(fields);
            return FetchData(entities, requaredProperties);

        }

        public ShapedEntity ShapeData(T entity, string? fields)
        {
            var requaredProperties = GetRequerdProperties(fields);
            return FetchDataForEntity(entity, requaredProperties);

        }

        private IEnumerable<PropertyInfo> GetRequerdProperties(string? fieldsString)
        {
            var PropertyInfoList = new List<PropertyInfo>();

            if (fieldsString is not null)
            {
                var propList = fieldsString.Split(",", StringSplitOptions.RemoveEmptyEntries);

                foreach (var item in propList)
                {
                    var field = Properties.FirstOrDefault(p => p.Name.Equals(item.Trim(), StringComparison.InvariantCultureIgnoreCase));
                    if (field is null)
                        continue;
                    PropertyInfoList.Add(field);

                }
            }
            else
                PropertyInfoList = Properties.ToList();


            return PropertyInfoList;
        }

        private ShapedEntity FetchDataForEntity(T entity, IEnumerable<PropertyInfo> requerdProperties)
        {
            var shapedObject = new ShapedEntity();

            foreach (var item in requerdProperties)
            {
                var objectpropertyvalue = item.GetValue(entity);
                shapedObject.Entity.TryAdd(item.Name, objectpropertyvalue);
            }

             shapedObject.Id = (int) entity.GetType().GetProperty("Id").GetValue(entity) ;
            return shapedObject;
        }

        private IEnumerable<ShapedEntity> FetchData(IEnumerable<T> entities, IEnumerable<PropertyInfo> requerdProperties)
        {

            var shapedList = new List<ShapedEntity>();
            foreach (var entity in entities)
            {
                var shapedObject = FetchDataForEntity(entity, requerdProperties);
                shapedList.Add(shapedObject);
            }
            return shapedList;
        }

    }
}
