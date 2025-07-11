using LAB_DataAccess.Entities;

namespace LAB_Buisness.DTOs
{
    public class PatientDto
    {
        public int PatientID { get; set; }
        public string? Name { get; set; }
        public byte Gender { get; set; }
        public byte Age { get; set; }
        public string? BloodTypeName { get; set; }
        public string? PatientCode { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
       
    }
}