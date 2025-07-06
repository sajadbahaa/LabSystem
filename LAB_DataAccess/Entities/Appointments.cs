
namespace LAB_DataAccess.Entities
{
    public class Appointments
    {
        public int AppoitmentID { get; set; }

        public int OrderID { get; set; }
        public OrdersAnalacyces Order { get; set; } = null!;

        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string? Note { get; set; }

        
    }
}
