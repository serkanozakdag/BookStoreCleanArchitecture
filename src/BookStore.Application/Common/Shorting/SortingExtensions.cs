using System.Linq.Dynamic.Core;
using System.Reflection;
using System.Text;
using BookStore.Domain.Entities;

namespace BookStore.Application.Common.Shorting
{

    public static class SortingExtensions
    {
        public static IQueryable<Book> ApplySorting(this IQueryable<Book> query, string orderBy)
        {
            if (string.IsNullOrEmpty(orderBy))
                return query.OrderBy(b => b.Id);

            var orderParams = orderBy.Trim().Split(",");
            var properties = typeof(Book).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            var orderqueryBuilder = new StringBuilder();

            foreach (var param in orderParams)
            {
                if (string.IsNullOrEmpty(param))
                    continue;

                var propertyFromQuaryName = param.Split(" ")[0];
                var objectproperty = properties.FirstOrDefault(x => x.Name.Equals(propertyFromQuaryName, StringComparison.InvariantCultureIgnoreCase));

                if (objectproperty is null)
                    continue;

                var direction = param.EndsWith(" desc") ? "descending" : "ascending";

                orderqueryBuilder.Append($"{objectproperty.Name.ToString()} {direction},");

            }

            var orderQuery = orderqueryBuilder.ToString().TrimEnd(',', ' ');
            if (orderQuery is null)
                query.OrderBy(b => b.Id);

            return query.OrderBy(orderQuery);
        }
    }
}
