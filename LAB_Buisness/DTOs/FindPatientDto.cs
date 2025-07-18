
namespace LAB_Buisness.DTOs
{
    public class FindPatientDto
    {
        FindPeopleDto FindPeople { get; set; } = null!;
        public string PatientCode { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public string? note { get; set; }
    }
}
