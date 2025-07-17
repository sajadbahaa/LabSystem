
namespace LAB_Buisness.DTOs
{
    public class DoctorsDto
    {
        public short DoctorID { get; set; }
        public string? Name { get; set; }
        public DateTime CreateAt { get; set; }
        public string? SpecialtiesName { get; set; }
        public string? SenderName { get; set; }
        public string UserId { get; set; } = string.Empty;

    }
}
