using Microsoft.Identity.Client;
using System.ComponentModel.DataAnnotations;

namespace LAB_DataAccess.Entities
{
    public class People
    {
        
        public int PersonID { get; set; }
        public string? Name { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public byte Gender { get; set; }
        public DateTime Birth { get; set; }
// edit blood type id 
        public int BloodTypeID { get; set; }
        public Patients ? Patient { get; set; }
        public  BloodTypes? BloodType { get; set; }
        public Doctors ? Doctor{ get; set; } 
        public required ApplicationUser User { get; set; }

    }
}
