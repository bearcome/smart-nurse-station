using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace SmartNurseStation.DBUtility
{
    /// <summary>
    /// EF 异步操作
    /// 仅针对单表操作
    /// </summary>
    public partial class EFHelper : IDisposable
    {
        public SmartNStationContext DbContext { get; private set; }
        public EFHelper(SmartNStationContext dbContext)
        {
            DbContext = dbContext;
        }

        /// <summary>
        /// 插入一条记录
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public async Task<int> InsertAsync<T>(T obj)
        {
            if (obj == null) return 0;
            await DbContext.AddAsync(obj);
            int res = await DbContext.SaveChangesAsync();
            DetachObject(obj);
            return res;

        }

        /// <summary>
        /// 插入多条记录
        /// </summary>
        /// <param name="objs"></param>
        /// <returns></returns>
        public async Task<int> InsertListAsync<T>(IEnumerable<T> objs) where T : class
        {
            if (objs == null || !objs.Any()) return 0;
            DbContext.AddRange((IEnumerable<object>)objs);
            int res = await DbContext.SaveChangesAsync();
            DetachList(objs);
            return res;
        }

        /// <summary>
        /// 更新一条记录
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public async Task<int> UpdateAsync<T>(T obj)
        {
            if (obj == null) return 0;
            DbContext.Update(obj);
            int res = await DbContext.SaveChangesAsync();
            DetachObject(obj);
            return res;
        }

        /// <summary>
        /// 更新多条记录
        /// </summary>
        /// <param name="objs"></param>
        /// <returns></returns>
        public async Task<int> UpdateListAsync<T>(IEnumerable<T> objs)
        {
            if (objs == null || !objs.Any()) return 0;
            DbContext.UpdateRange((IEnumerable<object>)objs);
            int res = await DbContext.SaveChangesAsync();
            DetachList(objs);
            return res;
        }

        /// <summary>
        /// 删除一条记录
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public async Task<int> DeleteAsync<T>(T obj) where T : class
        {
            if (obj == null) return 0;
            DbContext.Set<T>().Remove(obj);
            int res = await DbContext.SaveChangesAsync();
            DetachObject(obj);
            return res;
        }

        /// <summary>
        /// 删除多条记录
        /// </summary>
        /// <param name="objs"></param>
        /// <returns></returns>
        public async Task<int> DeleteListAsync<T>(IEnumerable<T> objs)
        {
            if (objs == null || !objs.Any()) return 0;
            DbContext.RemoveRange((IEnumerable<object>)objs);
            int res = await DbContext.SaveChangesAsync();
            DetachList(objs);
            return res;
        }

        /// <summary>
        /// 根据Id 查找一条记录
        /// </summary>
        /// <param name="keyValues">Id</param>
        /// <returns></returns>
        public async Task<T?> FindAsync<T>(params object[] keyValues) where T : class
        {
            return await DbContext.FindAsync<T>(keyValues);
        }

        /// <summary>
        /// 根据条件表达式查一条记录
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public async Task<T?> GetAsync<T>(Expression<Func<T, bool>>? predicate) where T : class
        {

            return predicate == null ?
                await DbContext.Set<T>().FirstOrDefaultAsync()
                : await DbContext.Set<T>().FirstOrDefaultAsync(predicate);
        }




        /// <summary>
        /// 根据条件表达式查多条记录
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public async Task<int> GetCountAsync<T>(Expression<Func<T, bool>>? predicate) where T : class
        {

            return predicate == null ?
                await DbContext.Set<T>().CountAsync()
                : await DbContext.Set<T>().Where(predicate).CountAsync();
        }



        /// <summary>
        /// 根据条件表达式查多条记录
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public async Task<List<T>> GetListAsync<T>(Expression<Func<T, bool>>? predicate) where T : class
        {
            IQueryable<T> dataPredicate = DbContext.Set<T>();
            if (predicate != null)
            {
                dataPredicate = dataPredicate.Where(predicate);
            }

            //dataPredicate = dataPredicate.OrderByStrProp(null, true);

            return await dataPredicate.ToListAsync();
        }


        private void DetachObject(object obj)
        {
            var entry = DbContext.Attach(obj);
            entry.State = EntityState.Detached;
            entry.DetectChanges();

        }

        private void DetachList<T>(IEnumerable<T> objs)
        {
            foreach (var obj in objs)
            {
#pragma warning disable CS8604 // 引用类型参数可能为 null。
                DetachObject(obj);
#pragma warning restore CS8604 // 引用类型参数可能为 null。
            }
        }

        public void Dispose()
        {
            DbContext.Dispose();
        }
    }
}
