namespace SmartNurseStation.DBUtility
{
    /// <summary>
    /// EF  同步操作
    /// 仅针对单表操作
    /// </summary>
    public partial class EFHelper : IDisposable
    {

        /// <summary>
        /// 插入一条记录
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public int Insert<T>(T obj)
        {
            if (obj == null) return 0;
            DbContext.Add(obj);
            int res = DbContext.SaveChanges();
            DetachObject(obj);
            return res;

        }


        /// <summary>
        /// 插入多条记录
        /// </summary>
        /// <param name="objs"></param>
        /// <returns></returns>
        public int InsertList<T>(IEnumerable<T> objs) where T : class
        {
            if (objs == null || !objs.Any()) return 0;
            DbContext.AddRange(objs);
            int res = DbContext.SaveChanges();
            DetachList(objs);
            return res;
        }

        /// <summary>
        /// 更新一条记录
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public int Update<T>(T obj)
        {
            if (obj == null) return 0;
            DbContext.Update(obj);
            int res = DbContext.SaveChanges();
            DetachObject(obj);
            return res;
        }

        /// <summary>
        /// 更新多条记录
        /// </summary>
        /// <param name="objs"></param>
        /// <returns></returns>
        public int UpdateList<T>(IEnumerable<T> objs)
        {
            if (objs == null || !objs.Any()) return 0;
            DbContext.UpdateRange((IEnumerable<object>)objs);
            int res = DbContext.SaveChanges();
            DetachList(objs);
            return res;
        }

        /// <summary>
        /// 删除一条记录
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public int Delete<T>(T obj)
        {
            if (obj == null) return 0;
            DbContext.Remove(obj);
            int res = DbContext.SaveChanges();
            DetachObject(obj);
            return res;
        }

        /// <summary>
        /// 删除多条记录
        /// </summary>
        /// <param name="objs"></param>
        /// <returns></returns>
        public int DeleteList<T>(IEnumerable<T> objs)
        {
            if (objs == null || !objs.Any()) return 0;
            DbContext.RemoveRange((IEnumerable<object>)objs);
            int res = DbContext.SaveChanges();
            DetachList(objs);
            return res;
        }
    }
}
