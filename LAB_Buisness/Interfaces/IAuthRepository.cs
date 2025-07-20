using LAB_Buisness.Auth.Model;
using LAB_Buisness.DTOs;
using LAB_Buisness.DTOs.Auth;

namespace LAB_Buisness.Interfaces
{
    public interface IAuthRepository
    {
        Task<AuthModel> RegisterAsync(RegisterModel model);
        Task<AuthModel> LoginAsync(TokenRequestModel model);
        Task<OperationResult> AddRoleAsync(RoleModel mpdel);
        Task<OperationResult> ChangePasswordAsync(ChangePasswordModel model);
        Task<OperationResult> ResetPasswordAsync(ResetPasswordModel model);
        Task<OperationResult> DeleteUserAsync(string username);
        Task<UserDto?> GetUserDetailsAsync(string username);
        Task<bool> IsUserExistsAsync(string username);
        Task<AuthModel> RefreshTokenAsync(string token);

        // Advanced / Optional
        Task<IEnumerable<UserDto>> GetAllUsersAsync();
        Task<OperationResult> RemoveRoleAsync(RoleModel model);
        Task<OperationResult> LockUserAsync(string userId);
        Task<OperationResult> UnlockUserAsync(string userId);
    }
}
