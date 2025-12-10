using System.Dynamic;
using System.Reflection;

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
        public IEnumerable<ExpandoObject> ShapeData(IEnumerable<T> entities, string? fields)
        {
            var requaredProperties = GetRequerdProperties(fields);
            return FetchData(entities, requaredProperties);

        }

        public ExpandoObject ShapeData(T entity, string? fields)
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

        private ExpandoObject FetchDataForEntity(T entity, IEnumerable<PropertyInfo> requerdProperties)
        {
            var shapedObject = new ExpandoObject();

            foreach (var item in requerdProperties)
            {
                var objectpropertyvalue = item.GetValue(entity);
                shapedObject.TryAdd(item.Name, objectpropertyvalue);
            }
            return shapedObject;
        }

        private IEnumerable<ExpandoObject> FetchData(IEnumerable<T> entities, IEnumerable<PropertyInfo> requerdProperties)
        {

            var shapedList = new List<ExpandoObject>();
            foreach (var entity in entities)
            {
                var shapedObject = FetchDataForEntity(entity, requerdProperties);
                shapedList.Add(shapedObject);
            }
            return shapedList;
        }

    }
}
