
namespace LAB_DataAccess.Entities
{
    public class Devices
    {
        public ushort DeviceID { get; set; }
        public string? DeviceName { get; set; }

        public ICollection<DeviceAndAnalysisRelations>? DeviceAndAnalysisRelations { get; set; }
    }
}
