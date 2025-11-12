namespace SmartNurseStation.ViewModel.Common
{
    public class ResponseModel
    {
        /// <summary>
        /// 状态码
        /// </summary>
        public ResponseStateCode StateCode { get; set; }

        /// <summary>
        /// 文字信息
        /// </summary>
        public string Message { get; set; }

        public ResponseModel()
        {
            StateCode = ResponseStateCode.OK;
            Message = "操作成功";
        }

        public bool IsOK => StateCode == ResponseStateCode.OK;

        #region 常用返回结构,避免频繁创建销毁  常用的可以继续添加
        public static readonly ResponseModel ArgsInvalid = new ResponseModel() { StateCode = ResponseStateCode.ArgsInvalid, Message = "参数无效" };
        public static readonly ResponseModel BadRequest = new ResponseModel() { StateCode = ResponseStateCode.ServerError, Message = "请求失败，请重试" };
        public static readonly ResponseModel Ok = new ResponseModel() { StateCode = ResponseStateCode.OK, Message = "操作成功" };
        public static readonly ResponseModel Unauthorized = new ResponseModel() { StateCode = ResponseStateCode.Unauthorized, Message = "您没有操作权限,请重新登录" };
        public static readonly ResponseModel ResourceAlreadyExist = new ResponseModel() { StateCode = ResponseStateCode.ResourceAlreadyExist, Message = "数据已存在" };
        #endregion
    }
    public class ResponseModel<T> : ResponseModel
    {
        public ResponseModel()
        {
        }
        /// <summary>
        /// 返回数据
        /// </summary>
        public T? Data { get; set; }

        public ResponseModel(T? obj) : base()
        {
            Data = obj;
        }

        public static readonly new ResponseModel<T> ArgsInvalid = new ResponseModel<T>() { StateCode = ResponseStateCode.ArgsInvalid, Message = "参数无效" };
        public static readonly new ResponseModel<T> BadRequest = new ResponseModel<T>() { StateCode = ResponseStateCode.ServerError, Message = "请求失败，请重试" };
        public static readonly new ResponseModel<T> Ok = new ResponseModel<T>() { StateCode = ResponseStateCode.OK, Message = "操作成功" };
        public static readonly new ResponseModel<T> Unauthorized = new ResponseModel<T>() { StateCode = ResponseStateCode.Unauthorized, Message = "您没有操作权限" };
        public static readonly new ResponseModel<T> ResourceAlreadyExist = new ResponseModel<T>() { StateCode = ResponseStateCode.ResourceAlreadyExist, Message = "数据已存在" };
    }
}
