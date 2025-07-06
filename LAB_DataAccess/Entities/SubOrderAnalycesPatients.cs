
namespace LAB_DataAccess.Entities
{
    public class SubOrderAnalycesPatients
    {
        public int SubOrderAnalycePatientID { get; set; }

        public int  AnalyceID { get; set; }
        public int OrderID { get; set; }
        public OrdersAnalacyces? Orders { get; set; }
        public Analyces Analyce { get; set; } = null!;
        public int PatientAnaliseID { get; set; }
        public AnalycesPatients? AnalycesPatients { get; set; }
        public SubOrdesrAnalycesResults? subOrdesrAnalycesResult { get; set; }

    }
}
