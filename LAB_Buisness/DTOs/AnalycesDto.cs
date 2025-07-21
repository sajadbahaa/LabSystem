namespace LAB_Buisness.DTOs
{
    public class AnalycesDto
    {
        public string CategoryID { get; set; } = string.Empty;
        public string AnylysisName { get; set; } = string.Empty;
        public string? Range { get; set; }
        public decimal? Price { get; set; }
        public short? Duration { get; set; }
        public string UserID { get; set; } = string.Empty;
    
        
    }
}
