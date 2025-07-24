
namespace LAB_DataAccess.Entities
{
    public class Results
    {
        public int ResultID { get; set; }
        public DateTime Date { get; set; }
        public string? AnalysisResult { get; set; }
        public string? Note { get; set; }
        public  SubOrdesrAnalycesResults? SubOrdesrAnalycesResult { get; set; }
    }
}
