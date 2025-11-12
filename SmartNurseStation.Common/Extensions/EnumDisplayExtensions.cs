using System.Collections.Concurrent;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace SmartNurseStation.Common.Extensions
{
    public static class EnumDisplayExtensions
    {
        private static ConcurrentDictionary<(Type, Enum), string> _context = new();

        /// <summary>
        /// 获取枚举描述
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetEnumDisplayName<T>(this T value) where T : Enum
        {

            var key = ValueTuple.Create(typeof(T), value);

            if (!_context.TryGetValue(key, out string ret))
            {
                MemberInfo[] memberInfos = typeof(T).GetMember(value.ToString());
                if (memberInfos.Length>0 && memberInfos[0].GetCustomAttributes(typeof(DisplayAttribute), false) is DisplayAttribute[] attrs && attrs.Length > 0)
                {
                    _context.TryAdd(key, attrs[0].Name);
                    return attrs[0].Name;
                }
                return value.ToString();

            }
            return ret;
        }

    }
}
