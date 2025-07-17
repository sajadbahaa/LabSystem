
namespace LAB_Buisness.DTOs
{
    public class AnalycesDto
    {
        public int AnalyssisID { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string? AnylysisName { get; set; }
        public string? Range { get; set; }
        public decimal? Price { get; set; }
        public short? Duration { get; set; }
        public string UserID { get; set; } = string.Empty;
      
    }
}
