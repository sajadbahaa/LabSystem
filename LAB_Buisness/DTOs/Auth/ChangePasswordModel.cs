
namespace LAB_Buisness.Auth.Model
{
    public class ChangePasswordModel
    {
        public string UserName { get; set; } = string.Empty;
        public string OldPassword { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
    }

}
