
namespace LAB_DataAccess.Entities
{
    public class DeviceAndAnalysisRelations
    {
        public short ID { get; set; }

        public int AnalysisID { get; set; }
        public Analyces Analysis { get; set; } = null!;

        public short DeviceID { get; set; }        
        public Devices Device { get; set; } = null!;
    }
}
