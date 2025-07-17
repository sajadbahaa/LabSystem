using Microsoft.AspNetCore.Identity;

namespace LAB_DataAccess.Entities
{
    public class ApplicationUser : IdentityUser
    {
      public string FullName { get; set; } = string.Empty;
    }
}
