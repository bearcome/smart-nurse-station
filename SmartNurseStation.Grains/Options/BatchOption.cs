namespace SmartNurseStation.Grains.Options
{
    public class BatchOption
    {
        /// <summary>
        /// 批保存 时间隔时间
        /// </summary>
        public TimeSpan BatchPeriod { get; set; } = TimeSpan.FromSeconds(10);
        /// <summary>
        ///  批保存 阈值
        /// </summary>
        public int MaxBatchSize { get; set; } = 200;

    }
}
