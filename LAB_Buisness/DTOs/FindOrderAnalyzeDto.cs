
namespace LAB_Buisness.DTOs;

public  class FindOrderAnalyzeDto
{
    public int OrderID { get; set; }
    public int PatientID { get; set; }
    public short? DoctorID { get; set; }
    public DateTime CreateAt { get; set; }
    public string? note { get; set; }
    public byte OrderStatus { get; set; }
    public string ? UserID { get; set; }
    public int ?SenderID { get; set; }
    public string? SenderName { get; set;}
}
