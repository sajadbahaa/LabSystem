
namespace LAB_Buisness.DTOs
{
    public  class OrderAnalyzeDto
    {
        public int OrderID { get; set; }
        public int PatientID { get; set; }
        public short? DoctorID { get; set; }
        public DateTime CreateAt { get; set; }
        public string? UserID { get; set; }
        public string? Notes { get; set; }
        public byte OrderStatus { get; set; }

        public string ?SenderName { get;set; }
        public List< AnalzePatientDtos> AnalayzesPatients { get; set; } = new ();
    }
}
