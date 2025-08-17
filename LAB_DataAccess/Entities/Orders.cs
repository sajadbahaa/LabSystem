namespace LAB_DataAccess.Entities
{
    public class Orders
    {
        public int OrderID { get; set; }

        public int PatientID { get; set; }
        public Patients? Patient { get; set; }

        public short ? DoctorID { get; set; }
        public Doctors? Doctor { get; set; }

        public DateTime CreateAt { get; set; }

        public string? UserID { get; set; }
        public ApplicationUser? User { get; set; }

        public string? note { get; set; }

        public Appointments? Appointments { get; set; }

        public byte OrderStatus { get; set; }
        public int? SenderID { get; set; }
        public Senders? Senders { get; set; }

        public ICollection<SubOrderAnalycesPatients>? SubOrderAnalycesPatients { get; set; }
    }
}