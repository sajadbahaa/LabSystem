
namespace LAB_Buisness.DTOs
{
    public class FindPatientDto
    {
       public  string ? Name { get; set; }
        public string PatientCode { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public string? note { get; set; }
    }
}
