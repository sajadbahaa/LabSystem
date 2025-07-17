namespace LAB_DataAccess.Entities
{
    public class Patients
    {
        public int PatientID { get; set; }
        public string Name { get; set; } = string.Empty;
        public byte Age { get; set; }
        public byte Gender { get; set; } 
        public string PatientCode { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string? Notes { get; set; } = string.Empty;

        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        public ICollection<OrdersAnalacyces> ?OrdersAnalacyces { get; set; }
    }
}
