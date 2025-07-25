
namespace LAB_Buisness.DTOs
{
    public  class DoctorsDto
    {
        public short DoctorID { get; set; }
        public string? Name { get; set; }
        public DateTime CreateAt { get; set; }
        public short? SpecialzeID { get; set; }
        public short? SenderID { get; set; }
        public string UserId { get; set; } = null!;
    }
}
