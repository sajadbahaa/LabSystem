
namespace LAB_Buisness.Interfaces.Auth
{
    public interface IAuthRepository
    {
        Task<bool> Register(string username, string password);
        Task<string> Login(string username, string password);
        Task<bool> UserExists(string username);
        Task<bool> ChangePassword(string username, string oldPassword, string newPassword);
        Task<bool> ResetPassword(string username, string newPassword);
        Task<bool> DeleteUser(string username);
        Task<string> GetUserDetails(string username);
    }
}
