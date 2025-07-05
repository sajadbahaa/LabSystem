
using LAB_DataAccess.Data;

namespace LAB_DataAccess.Entities
{
    public class Doctors
    {
        public ushort DoctorID { get; set; }

        public int PersonID { get; set; }
        public Persons? Persons { get; set; }

        public DateTime CreateAt { get; set; }

        public ushort SpecialzeID { get; set; }
        public Speciliazees? Specialties { get; set; }

        public ushort SenderID { get; set; }
        public Senders? Senders { get; set; }

        public string? UserID { get; set; }
        public ApplicationUser? User { get; set; }
    }
}
