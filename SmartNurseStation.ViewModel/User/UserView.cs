using SmartNurseStation.Common.Attributes;

namespace SmartNurseStation.ViewModel.User
{
    public class UserView
    {
        public Guid UserId { get; set; }
        [Display(Name = "用户名")]
        [DefSort]
        public string UserName { get; set; }
        [Display(Name = "姓名")]
        public string RealName { get; set; }
        public Guid DeptmentId { get; set; }
        [Display(Name = "科室")]
        public string DeptmentName { get; set; }
        public Guid RoleId { get; set; }
        [Display(Name = "角色")]
        public string RoleName { get; set; }
    }
}
