using System.Collections.Concurrent;
using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using System.Reflection;

namespace SmartNurseStation.Common.Extensions
{
    public static class MemberExtensions
    {
        private static ConcurrentDictionary<(Type, MemberInfo), string> _context = new ConcurrentDictionary<(Type, MemberInfo), string>();

        /// <summary>
        /// 获取类型T的属性M 的 DisplayAttribute 描述
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="M"></typeparam>
        /// <param name="instance"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        public static string GetMemberDisplayName<T, M>(this Expression<Func<T, M>> expression)
        {

            if (expression.Body is not MemberExpression memberExpression)
                return string.Empty;


            var key = ValueTuple.Create<Type, MemberInfo>(typeof(T), memberExpression.Member);
            if (!_context.TryGetValue(key, out string name))
            {
                name = memberExpression.Member.IsDefined(typeof(DisplayAttribute)) ?
                    (memberExpression.Member.GetCustomAttribute(typeof(DisplayAttribute)) as DisplayAttribute)!.Name
                    :
                    memberExpression.Member.Name;
                _context.TryAdd(key, name);
            }

            return name;

        }

    }

}
