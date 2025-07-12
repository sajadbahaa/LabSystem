using LAB_DataAccess.Entities;

namespace LAB_Buisness.DTOs
{
    public class AnalycesDto
    {
        public int AnalyssisID { get; set; }
        public ushort CategoryID { get; set; }
        public string? AnylysisName { get; set; }
        public string? Range { get; set; }
        public decimal? Price { get; set; }
        public short? Duration { get; set; }
        public string UserID { get; set; } = null!;
      
    }
}
