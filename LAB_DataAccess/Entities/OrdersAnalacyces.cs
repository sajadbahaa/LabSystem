
using LAB_DataAccess.Data;

namespace LAB_DataAccess.Entities
{
    public class OrdersAnalacyces
    {
        public int OrderID { get; set; }

        public int PatientID { get; set; }
        public Patients? Patients { get; set; }

        public ushort DoctorID { get; set; }
        public Doctors? Doctors { get; set; }

        public DateTime CreateAt { get; set; }

        public string? UserID { get; set; }
        public ApplicationUser? User { get; set; }

        public string? Notes { get; set; }

    }
}
