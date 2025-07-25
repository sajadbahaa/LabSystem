
namespace LAB_Buisness.DTOs;

public  class FindOrderAnalyzeDto
{
    public int PatientID { get; set; }
    public short? DoctorID { get; set; }
    public DateTime CreateAt { get; set; }
    public string? note { get; set; }
    public byte OrderStatus { get; set; }
    public string ? UserID { get; set; }
}
