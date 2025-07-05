
namespace LAB_DataAccess.Entities
{
    public class SubOrdesrAnalycesResults
    {
        public int ID { get; set; }

        public int SubOrderAnalycePatientID { get; set; }
        public SubOrderAnalycesPatients? SubOrderAnalycesPatients { get; set; }

        public int ResultAnalyceID { get; set; }
        public Results? ResultAnalyces { get; set; }
    }
}
