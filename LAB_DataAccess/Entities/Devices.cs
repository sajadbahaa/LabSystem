
namespace LAB_DataAccess.Entities
{
    public class Devices
    {
        public short DeviceID { get; set; }
        public string DeviceName { get; set; } = string.Empty;

        public ICollection<DeviceAndAnalysisRelations>? DeviceAndAnalysisRelations { get; set; }
    }
}
