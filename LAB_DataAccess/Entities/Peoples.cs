using Microsoft.Identity.Client;
using System.ComponentModel.DataAnnotations;

namespace LAB_DataAccess.Entities
{
    public class Peoples
    {
        
        public int PersonID { get; set; }
        public string? Name { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public byte Gender { get; set; }
        public byte Age { get; set; }
        public Patients ? Patient { get; set; }
        public Doctors ? Doctor{ get; set; } 
        public required ApplicationUser User { get; set; }

    }
}
