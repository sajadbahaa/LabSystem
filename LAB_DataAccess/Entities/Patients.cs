namespace LAB_DataAccess.Entities
{
    public class Patients 
    {
        public int PatientID { get; set; }
        public int PersonID { get; set; }
        public string PatientCode { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string? Note { get; set; } 

        public string ? UserId { get; set; } 
        
        public ApplicationUser? User { get; set; }

        public People Person { get; set; } = null!;
        public ICollection<OrdersAnalacyces> ?OrdersAnalacyces { get; set; }
    }
}
