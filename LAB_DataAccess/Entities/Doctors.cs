namespace LAB_DataAccess.Entities
{
    public class Doctors
    {
        public short DoctorID { get; set; }

        public string Name { get; set; } = string.Empty;
        public string? SpecialtiesName { get; set; }
        public DateTime CreateAt { get; set; }

        public short? SenderID { get; set; }
        public Senders? Senders { get; set; }

        public string UserId { get; set; } = null!;
        public ApplicationUser? User { get; set; }

        public ICollection<OrdersAnalacyces>? ordersAnalacyces { get; set; }

    }
}
