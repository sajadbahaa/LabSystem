
namespace LAB_Buisness.Auth.Model
{
    public class RegisterModel
    {
        public string FullName { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
    }
}
