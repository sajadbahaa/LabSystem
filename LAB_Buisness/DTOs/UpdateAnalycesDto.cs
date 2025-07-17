using LAB_DataAccess.Entities;

namespace LAB_Buisness.DTOs
{
    public class UpdateAnalycesDto
    {
        public string? AnylysisName { get; set; }
        public string? Range { get; set; }
        public decimal? Price { get; set; }
        public short? Duration { get; set; }
    }
}
