
namespace LAB_Buisness.Auth.Model
{
    public class AuthModel
    {
        public string Message { get; set; } = string.Empty;
        public bool IsAuthenticated { get; set; } = false;
        public string UserName { get; set; } = string.Empty;
        public string Phones { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public List<string> Roles { get; set; } = [];
        public string? UserId { get; set; } = null;
        public DateTime ExpiresOn { get; set; }
    }
}
