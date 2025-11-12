using System.Collections.Concurrent;
using System.Linq.Expressions;
using System.Reflection;
using SmartNurseStation.Common.Attributes;

namespace SmartNurseStation.Common.Extensions
{
    public static class IQueryableExtensions
    {

        private static ConcurrentDictionary<PropKey, PropValue> _typeQueryContext = new();

        /// <summary>
        /// 根据 属性名 字符串 设置linq 排序表达式
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="source"></param>
        /// <param name="sortProperty"></param>
        /// <param name="Asc"></param>
        /// <returns></returns>
        public static IQueryable<T> OrderByStrProp<T>(this IQueryable<T> source, string? sortProperty)
        {
            var type = typeof(T);
            bool Asc = false;

            var key = new PropKey { Type=type, SortPropName=sortProperty };
            if (!_typeQueryContext.TryGetValue(key, out PropValue sortVal))
            {
                PropertyInfo? property = null;
                if (!string.IsNullOrEmpty(sortProperty))
                {
                    property = type.GetProperty(sortProperty, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
                }
                if (property == null)
                {
                    property = type.GetProperties().FirstOrDefault(p => p.IsDefined(typeof(DefSortAttribute), false));
                    if (property == null)
                        throw new Exception($"{typeof(T)} OrderByStrProp Error");
                    Asc = property.GetCustomAttribute<DefSortAttribute>().Asc;
                }
                sortVal = new PropValue { PropertyInfo = property, Asc = Asc };
                _typeQueryContext.TryAdd(key, sortVal);
            }


            var parameter = Expression.Parameter(type, "p");
            var propertyAccess = Expression.MakeMemberAccess(parameter, sortVal.PropertyInfo);
            var orderByExp = Expression.Lambda(propertyAccess, parameter);
            var typeArguments = new[] { type, sortVal.PropertyInfo.PropertyType };
            var methodName = Asc ? "OrderBy" : "OrderByDescending";
            var resultExp = Expression.Call(typeof(Queryable), methodName, typeArguments, source.Expression, Expression.Quote(orderByExp));

            return source.Provider.CreateQuery<T>(resultExp);
        }

        public class PropKey
        {
            public Type Type { get; set; }
            public string? SortPropName { get; set; }
        }
        public class PropValue
        {
            public PropertyInfo PropertyInfo { get; set; }
            public bool Asc { get; set; }
        }
    }

}
