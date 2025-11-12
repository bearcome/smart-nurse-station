namespace SmartNurseStation.ViewModel.DataTransfer
{
    public class ResponseOptions
    {
        /// <summary>
        /// 是否启用 ResponseModel 这层
        /// </summary>
        public bool Enable { get; set; }
        /// <summary>
        /// ResponseModel StateCode 的 json序列化名 
        /// </summary>
        public string ResponseCode { get; set; }
        /// <summary>
        /// 成功调用标识
        /// SuccessCode值
        /// </summary>
        public int SuccessCode { get; set; }
        /// <summary>
        /// 数据属性  json序列化名
        /// </summary>
        public string Data { get; set; }
    }
}
