
namespace LAB_Buisness.DTOs
{
    public class OrderResultAnalyzeDtos
    {
        public int OrderID { get; set; }
        public List<ResultsDto> ResultAnalyzes { get; set; } = new();
    }
}