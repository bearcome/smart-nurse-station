using SmartNurseStation.Constant;

namespace SmartNurseStation.ViewModel.User
{
    public class UserPwdEdit
    {
        [Display(Name = "原密码")]
        [RegularExpression(Constants.PasswordRegex, ErrorMessage = Constants.PasswordRegWarn)]
        public string UserPasswordOriginal { get; set; }
        [Display(Name = "新密码")]
        [RegularExpression(Constants.PasswordRegex, ErrorMessage = Constants.PasswordRegWarn)]
        public string UserPasswordNew { get; set; }
        [Display(Name = "确认密码")]
        [RegularExpression(Constants.PasswordRegex, ErrorMessage = Constants.PasswordRegWarn)]
        [Compare("UserPasswordNew")]
        public string UserPasswordConfirm { get; set; }

    }
}
