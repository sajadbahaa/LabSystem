
namespace LAB_Buisness.DTOs
{
    public class PatientDto
    {
        public int PatientID { get; set; }
        public string Name { get; set; } = string.Empty;
        public byte Age { get; set; }
        public string PatientCode { get; set; } = null!;
        public byte Gender { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? Notes { get; set; }
        public string UserId { get; set; } = string.Empty;
    }
}
