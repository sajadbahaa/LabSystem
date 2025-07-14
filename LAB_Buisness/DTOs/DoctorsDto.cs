
namespace LAB_Buisness.DTOs
{
    public  class DoctorsDto
    {
        public short DoctorID { get; set; }
        public string? Name { get; set; }
        public byte Gender { get; set; }
        public byte Age { get; set; }

        public ushort SpeciliazeID { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }

        public DateTime ? CreateAt { get; set; }


        public short? SenderID { get; set; }

        public string? UserID { get; set; } 


    }
}
