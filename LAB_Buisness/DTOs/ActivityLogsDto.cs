
namespace LAB_Buisness.DTOs;

public class ActivityLogsDto
{
    public int AuditLogID { get; set; }
    public string? UserName { get; set; }
    public string? Department { get; set; }
    public string? Description { get; set; }
    public DateTime EventDate { get; set; }
    public string? DeviceInfo { get; set; }
}
