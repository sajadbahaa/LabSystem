namespace LAB_Buisness.DTOs;

public class AnalycesDto
{
    public int AnalyssisID { get; set; }
    public short CategoryID { get; set; }
    public string AnylysisName { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public string Range { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public short Duration { get; set; }
    public string UserID { get; set; } = string.Empty;
    public List<short> DeviceID { get; set; } = [];
}
