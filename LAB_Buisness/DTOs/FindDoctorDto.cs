
namespace LAB_Buisness.DTOs;


public class FindDoctorDto
{
    public short DoctorID { get; set; }
    public string? Name { get; set; }
    public DateTime CreateAt { get; set; }
    public short? SpecialzeID { get; set; }
    public string? SpecialzeName { get; set; }
    public string UserId { get; set; } = null!;
}