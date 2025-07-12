namespace LAB_DataAccess.Entities
{
    public class Analyces
    {
        public int AnalyssisID { get; set; }

        public ushort CategoryID { get; set; }
        public Categories Categories { get; set; } = null!;

        public string? AnylysisName { get; set; }
        public string? Range { get; set; }
        public decimal? Price { get; set; }
        public short? Duration { get; set; }

        public string UserID { get; set; } = null!;
        public ApplicationUser User { get; set; } = null!;

        public ICollection<DeviceAndAnalysisRelations>? DeviceAndAnalysisRelations { get; set; } = [];
        public SubOrderAnalycesPatients ?SubOrderAnalycesPatient { get; set; }
    
    }
}
