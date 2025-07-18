
namespace LAB_Buisness.DTOs
{
    public class AddPatientDto
    {
        public AddPeopleDto AddPeople { get; set; } = null!;
        public string PatientCode { get; set; } = null!;  
        public DateTime CreatedAt { get; set; }
        public string ? note { get; set; }
        public string ?UserId { get; set; } 
    
    }
}
