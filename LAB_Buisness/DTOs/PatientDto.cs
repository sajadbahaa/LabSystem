
namespace LAB_Buisness.DTOs;

public class PatientDto
{
    public int PatientID { get; set; }
    public string? Name { get; set; }
    public byte? Age { get; set; }
    public byte? gender { get; set; }
    public string? Phone { get; set; }
    public string PatientCode { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public string? Notes { get; set; }
    public string? SenderName { get; set; }
    public string? UserId { get; set; }
}