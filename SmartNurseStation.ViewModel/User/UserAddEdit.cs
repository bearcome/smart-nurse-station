using SmartNurseStation.Common.Attributes;
using SmartNurseStation.Constant;

namespace SmartNurseStation.ViewModel.User
{
    public class UserAddEdit
    {
        public Guid UserId { get; set; }
        [Display(Name = "用户名")]
        [Required]
        public string UserName { get; set; }
        [Display(Name = "密码")]
        [RegularExpression(Constants.PasswordRegex, ErrorMessage = Constants.PasswordRegWarn)]
        public string UserPassword { get; set; }
        [Display(Name = "确认密码")]
        [RegularExpression(Constants.PasswordRegex, ErrorMessage = Constants.PasswordRegWarn)]
        [Compare("UserPassword")]
        public string UserPassword2 { get; set; }
        [Required]
        [MaxLength(50)]
        [Display(Name = "姓名")]
        public string RealName { get; set; }
        [GuidNotEmpty]
        [Display(Name = "科室")]
        public Guid DeptmentId { get; set; }
        [GuidNotEmpty]
        [Display(Name = "角色")]
        public Guid RoleId { get; set; }
        [Display(Name = "分组")]
        public Guid? Group { get; set; }
    }
}
