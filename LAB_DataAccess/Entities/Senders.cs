
namespace LAB_DataAccess.Entities
{
    public class Senders
    {
        // tomorrow
        public short SenderID { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }

        public Doctors? Doctor { get; set; } // One-to-One relationship with Doctor
    }
}
