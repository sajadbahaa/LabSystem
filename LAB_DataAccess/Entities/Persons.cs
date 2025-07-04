
using LAB_DataAccess.Data;
using System.ComponentModel.DataAnnotations;

namespace LAB_DataAccess.Entities
{
    public class Persons
    {
        [Key]
        public int PersonID { get; set; }
        public string? Name { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public byte Gender { get; set; }
        public DateTime Birth { get; set; }

        public required ICollection<ApplicationUser> User { get; set; }

    }
}
