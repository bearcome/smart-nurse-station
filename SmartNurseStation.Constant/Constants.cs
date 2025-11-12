namespace SmartNurseStation.Constant
{
    public class Constants
    {


        #region Orleans
        public const string OrleansClusterId = "SmartNurseStationClusterId";
        public const string OrleansServiceId = "SmartNurseStationServiceId";

        public const string MysqlInvariant = "MySql.Data.MySqlClient"; // for mysql

        public const string OrleansUserContextKey = nameof(OrleansUserContextKey);

        public const string SimpleMessageStream = nameof(SimpleMessageStream);
        //public const string WarningStreamNameSpace = nameof(WarningStreamNameSpace);
        #endregion


        #region Format
        /// <summary>
        /// yyyy-MM
        /// </summary>
        public const string DateMonthFormat = "yyyy-MM";

        /// <summary>
        /// yyyy-MM-dd
        /// </summary>
        public const string DateFormat = "yyyy-MM-dd";
        /// <summary>
        /// yyyy.MM.dd
        /// </summary>
        public const string DateFormatDot = "yyyy.MM.dd";
        /// <summary>
        /// yyyy-MM-dd:HH:mm
        /// </summary>
        public const string DateTimeFormatNoSecond = "yyyy-MM-dd HH:mm";

        /// <summary>
        /// yyyy-MM-dd:HH:mm:ss
        /// </summary>
        public const string DateTimeFormatWithSecond = "yyyy-MM-dd HH:mm:ss";

        /// <summary>
        /// yyyyMMddHHmmssfff
        /// </summary>
        public const string DateTimeFormatWithMS = "yyyyMMddHHmmssfff";

        /// <summary>
        /// yyyy年MM月dd日HH时mm分
        /// </summary>
        public const string LocalDateTimeFormat = "yyyy年MM月dd日HH时mm";

        #endregion


        #region JWT     
        public const string JWTConfigKey = "JwtSettings";
        public const string JwtTokenName = "token";
        public const string ClaimTypes_UserId = "UserId";
        public const string ClaimTypes_DeptId = "DeptId";
        #endregion

        /// <summary>
        /// 本机物理路径 的访问路径
        /// </summary>
        public const string ExtRequestPath = "/filecontent";

        public static char[] SplitChars = new char[] { ',', '，' };


        #region FileDirectory
        /// <summary>
        /// 对应路径wwwroot/tagimg/***.png
        /// </summary>
        public const string TagImgDirectory = "/tagtemp/{0}.bmp";
        #endregion



        #region RegularExpresss  正则表达式
        public const string MobileRegWarn = "手机号格式不正确";
        public const string MobileRegex = @"^[1]+[3-9]+\d{9}"; //精准版 @"^(13[0-9]|14[579]|15[0-3,5-9]|16[6]|17[0135678]|18[0-9]|19[89])\d{8}$")
        public const string ChineseIDRegex = @"(^\d{18}$)|(^\d{17}(\d|X|x)$)|(^\d{15}$)";
        //指定长度的数字
        public const string NumberRegex = "^\\d{{{0}}}$";

        //(?=.*[0-9])                     #必须包含数字
        //(?=.*[a-zA-Z])                  #必须包含小写或大写字母
        //(?=([\x21 -\x7e]+)[^a-zA-Z0-9])  #必须包含特殊符号
        //.{8,30}                         #至少8个字符，最多30个字符
        //密码强度验证
        public const string PasswordRegWarn = "密码必须包含数字、字母 总长度6-30位";
        public const string PasswordRegex = "(?=.*[0-9])(?=.*[a-zA-Z]).{6,30}";

        #endregion

        #region MQTT
        public const string MqttUser = "A36686E2-913B-4BCF-BDB0";
        public const string MqttPwd = "6751C047-33A5-4FB3-A68F";

        #region 输液泵

        /// <summary>
        /// 病人信息主题
        /// patient/{deptId}/{patientId}
        /// </summary>
        public const string PatientCardSubFilter = "patient/+/+";
        public const string PatientCardSubFormat = "patient/{0}/{1}";


        /// <summary>
        /// 前端订阅topic
        /// 输液/deptId/groupId/patientId
        /// </summary>
        public const string InfusionPumpWebSubFilter = "infusionpump/+/+/+";
        public const string InfusionPumpWebSubFormat = "infusionpump/{0}/{1}/{2}";
        #endregion


        #region 床头牌主题
        public const string LabelSubTopic = "test/refresh/queue";
        public const string LabelPubTopic = "test/refresh/notify";
        #endregion


        #region PDA扫码+体温

        /// <summary>
        /// PDA 扫码发布的topic  服务端Client接受并处理  scan/{pageid:guid}
        /// </summary>
        public const string PDAScanPubFilter = "scan/+";
        public const string PDAScanPubFormat = "scan/{0}";

        /// <summary>
        /// 体温
        /// </summary>
        public const string TempPubFilter = "temp/+";
        public const string TempPubFormat = "temp/{0}";


        /// <summary>
        /// 服务端接受PDA内容 处理后发布 topic    infusionbind/pagient/{pageid:guid}
        /// </summary>
        public const string InfusionBind_Patient_WebPubFilter = "infusionbind/patient/+";
        public const string InfusionBind_Patient_WebPubFormat = "infusionbind/patient/{0}";


        public const string PumpBind_Pump_WebPubFilter = "pumpbind/pump/+";
        public const string PumpBind_Pump_WebPubFormat = "pumpbind/pump/{0}";


        #endregion


        #region Call
        /// <summary>
        /// 分机呼叫 topic   call/{deptId}
        /// </summary>
        public const string PhonePubFilter = "call/+";
        public const string PhonePubFormat = "call/{0}";

        #endregion


        #endregion


        #region APP Mobile

        public const string ScanBroadcast = "com.barcode.sendBroadcast";
        public const string TemperatureBroadcast = "com.temp.sendBroadcast";
        #endregion

        #region 输液

        /// <summary>
        /// 输液完成预警 会持续发， 使用此间隔防止连续发送预警信息
        /// </summary>
        public const int InfusionWarnIntervalMinutes = 3;
        #endregion

    }
}
