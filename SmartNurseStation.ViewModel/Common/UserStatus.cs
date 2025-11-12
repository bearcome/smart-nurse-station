namespace SmartNurseStation.ViewModel.Common
{
    public class UserStatus
    {
        public Guid UserId { get; set; }
        public Guid DeptId { get; set; }
        public string Roles { get; set; }
        public Guid? GroupId { get; set; }
    }
}
