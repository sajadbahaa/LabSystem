using LAB_DataAccess.Entities;

namespace LAB_Buisness.DTOs.Patients
{
    public class PatientUpdateDto
    {
        public int PatientID { get; set; }
        public byte BloodTypeID { get; set; }
        public string? PatientCode { get; set; }
        public string? UserID { get; set; }
    }

}
