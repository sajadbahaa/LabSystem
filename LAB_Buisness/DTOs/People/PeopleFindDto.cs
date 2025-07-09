using LAB_DataAccess.Entities;

namespace LAB_Buisness.DTOs.People
{
    public class PeopleFindDto
    {
        public int PersonID { get; set; }
        public string? Name { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public byte Gender { get; set; }
        public DateTime Birth { get; set; }
    }

}
