using LAB_DataAccess.Entities;

namespace LAB_Buisness.DTOs
{
    public class UpdatePatientDto
    {
        public byte BloodTypeID { get; set; }
        public string? PatientCode { get; set; }

        public UpdatePeopleDto ? UpdatePeopleDto { get; set; }

       
    }
}