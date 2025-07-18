
namespace LAB_Buisness.DTOs
{
    public class UpdatePatientDto
    {
        public string PatientCode { get; set; } = null!;
        public string? Notes { get; set; }
        public string? UserId { get; set; }    
    }
}
