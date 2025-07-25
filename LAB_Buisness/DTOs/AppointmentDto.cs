
namespace LAB_Buisness.DTOs;

public class AppointmentDto
{
    public int AppoitmentID { get; set; }
    public int OrderID { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string? Note { get; set; }

    //// معلومات من Order
    //public string? PatientName { get; set; }
    //public string? AnalysisName { get; set; }
}