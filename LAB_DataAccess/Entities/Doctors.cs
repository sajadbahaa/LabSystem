namespace LAB_DataAccess.Entities
{
    public class Doctors
    {
        public short DoctorID { get; set; }
        public int PersonID { get; set; }
        public short? SenderID { get; set; }
        public DateTime CreateAt { get; set; }

        public Senders? Senders { get; set; }

        public string UserId { get; set; } = null!;
        
        public ApplicationUser? User { get; set; }

        public short SpecialzeID { get; set; }
        //SpecialzeID

        public ICollection<OrdersAnalacyces>? ordersAnalacyces { get; set; }
        
        public Speciliazees? speciliaze { get; set; }
        public People? Person { get; set; }

    }
}
