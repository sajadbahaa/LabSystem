using LAB_DataAccess.Entities;

namespace LAB_Buisness.DTOs
{
    public class PatientDto
    {
        public int PatientID { get; set; }

        // ربط مع شخص (Person)
        public string? PersonName { get; set; }
        public byte Gender { get; set; }
        public byte Age { get; set; }

        public string? BloodTypeName { get; set; }

        public string? PatientCode { get; set; }
        public DateTime CreatedAt { get; set; } 

        // تفاصيل الطلبات الخاصة بالمريض (اختياري)
        public List<OrdersAnalacyces>? OrdersAnalacyces { get; set; }
    }

}
