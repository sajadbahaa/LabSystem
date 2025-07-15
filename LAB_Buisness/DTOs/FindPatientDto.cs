using LAB_DataAccess.Entities;

namespace LAB_Buisness.DTOs
{
    public class FindPatientDto
    {
        public FindPeopleDto PersonDto { get; set; } = new FindPeopleDto();
        public string ?BloodName { get; set; }
        public string? PatientCode { get; set; }  
    }
}