namespace LAB_DataAccess.Entities
{
    public class Patients
    {
        public int PatientID { get; set; }

        public int PersonID { get; set; }
        public People? Persons { get; set; }

        public byte BloodTypeID { get; set; }
        public BloodTypes? BloodTypes { get; set; }

        public string? PatientCode { get; set; }
        public DateTime CreatedAt { get; set; }

        public string? UserID { get; set; }
        public ApplicationUser? User { get; set; }

        public ICollection<OrdersAnalacyces> ?ordersAnalacyces { get; set; }
   
    }
}
