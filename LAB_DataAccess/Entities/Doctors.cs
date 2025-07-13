namespace LAB_DataAccess.Entities
{
    public class Doctors
    {
        public short DoctorID { get; set; }

        public int PersonID { get; set; }
        public Peoples? Persons { get; set; }

        public DateTime CreateAt { get; set; }

        public ushort SpecialzeID { get; set; }
        public Speciliazees? Specialties { get; set; }

        public short ? SenderID { get; set; }
        public Senders? Senders { get; set; }

        public string? UserID { get; set; }
        public ApplicationUser? User { get; set; }
        public ICollection<OrdersAnalacyces>? ordersAnalacyces { get; set; }

    }
}
