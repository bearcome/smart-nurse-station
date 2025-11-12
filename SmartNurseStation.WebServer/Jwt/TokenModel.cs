namespace SmartNurseStation.WebServer.Jwt
{
    public class TokenModel
    {
        public Guid UserId { get; set; }

        public Guid RoleId { get; set; }
    }
}
