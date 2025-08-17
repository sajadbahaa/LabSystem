namespace LAB_DataAccess.Entities
{
    public class Patients
    {
        public int PatientID { get; set; }
        public int PersonID { get; set; }
        public string PatientCode { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string? Notes { get; set; }

        public int? SenderID { get; set; }
        public Senders? Senders { get; set; }

        public string ? UserId { get; set; }
        public ApplicationUser? User { get; set; }

        public People Person { get; set; } = null!;
        public ICollection<Orders> ?OrdersAnalacyces { get; set; }
    }
}
