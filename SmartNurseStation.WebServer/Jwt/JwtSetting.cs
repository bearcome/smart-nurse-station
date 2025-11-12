namespace SmartNurseStation.WebServer.Jwt
{
    public class JwtSetting
    {
        /// <summary>
        /// token颁发者
        /// </summary>
        public string JwtIssuer { get; set; }
        /// <summary>
        /// 主题
        /// </summary>
        public string JwtSub { get; set; }
        /// <summary>
        /// token可以给那些客户端使用 受众
        /// </summary>
        public string JwtAudience { get; set; }
        /// <summary>
        /// 加密key
        /// </summary>
        public string JwtSecretKey { get; set; }
        /// <summary>
        /// 过期时间（分钟）
        /// </summary>
        public int JwtExpiresMinute { get; set; } = 300;
    }
}
