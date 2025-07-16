
namespace LAB_Buisness.DTOs
{
    public class AddAppointmentDto
    {
        public int OrderID { get; set; }

        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string? Note { get; set; }
    }
}
