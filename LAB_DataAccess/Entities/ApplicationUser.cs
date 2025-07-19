using Microsoft.AspNetCore.Identity;

namespace LAB_DataAccess.Entities
{
    public class ApplicationUser : IdentityUser
    {
      public string FullName { get; set; } = string.Empty;

        public ICollection<DaliyNotes>? DaliyNotes { get; set; } = new List<DaliyNotes>();
    }
}
