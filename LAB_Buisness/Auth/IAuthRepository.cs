using LAB_Buisness.Auth.Model;

namespace LAB_Buisness.Auth
{
    public interface IAuthRepository
    {
        Task<AuthModel> RegisterAsync(RegisterModel model);
        Task<AuthModel> LoginAsync(TokenRequestModel model);
        Task<bool> UserExists(string username);
        Task<bool> ChangePassword(string username, string oldPassword, string newPassword);
        Task<bool> ResetPassword(string username, string newPassword);
        Task<bool> DeleteUser(string username);
        Task<string> GetUserDetails(string username);
    }
}
