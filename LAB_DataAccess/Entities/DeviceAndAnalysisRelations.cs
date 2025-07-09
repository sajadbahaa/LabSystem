
namespace LAB_DataAccess.Entities
{
    public class DeviceAndAnalysisRelations
    {
        public ushort ID { get; set; }

        public int AnalysisID { get; set; }
        public Analyces? Analysis { get; set; }

        public ushort DeviceID { get; set; }        
        public Devices? Device { get; set; }
    }
}
