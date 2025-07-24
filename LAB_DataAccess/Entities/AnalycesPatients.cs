
namespace LAB_DataAccess.Entities
{
    public class AnalycesPatients
    {
        public int AnylisePatientID { get; set; }

        public int AnaliyseID { get; set; }
        public Analyces Analyces { get; set; } = null!;

        public SubOrderAnalycesPatients ? SubOrderAnalycesPatient { get; set; }

        public bool IsComplete { get; set; } = false;

    }
}
