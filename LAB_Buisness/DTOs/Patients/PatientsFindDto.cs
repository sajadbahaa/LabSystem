using LAB_Buisness.DTOs.BloodTypes;
using LAB_Buisness.DTOs.People;
using LAB_DataAccess.Entities;

namespace LAB_Buisness.DTOs.Patients
{
    public class PatientFindDto
    {
        public int PatientID { get; set; }
        public BloodTypesFindDto? BloodType { get; set; }
        public string? PatientCode { get; set; }
        public DateTime CreatedAt { get; set; }
        public PeopleFindDto? PersonInfo { get; set; }
    }

}
