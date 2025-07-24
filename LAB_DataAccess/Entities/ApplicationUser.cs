using Microsoft.AspNetCore.Identity;

namespace LAB_DataAccess.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public DateTime? LastLoginDate { get; set; }
        public List<RefreshToken>? RefreshTokens { get; set; }
    
        public ICollection<OrdersAnalacyces> Orders { get; set; } = new List<OrdersAnalacyces>();

    }
}
