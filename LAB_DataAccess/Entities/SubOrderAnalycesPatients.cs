
namespace LAB_DataAccess.Entities
{
    public class SubOrderAnalycesPatients
    {
        public int SubOrderAnalycePatientID { get; set; }
        public int OrderID { get; set; }
        public Orders Order { get; set; } = null!;
        public int PatientAnaliseID { get; set; }
        public AnalycesPatients AnalycesPatients { get; set; } = null!;
        public SubOrdesrAnalycesResults? subOrdesrAnalycesResult { get; set; }

    }
}
