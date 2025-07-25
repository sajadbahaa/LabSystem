namespace LAB_DataAccess.Entities
{
    public class Analyces
    {
        public int AnalyssisID { get; set; }

        public short CategoryID { get; set; }
        public Categories? Categories { get; set; }

        public string ?AnylysisName { get; set; }
        public string? Unit { get; set; }
        public string? Range { get; set; }
        public decimal Price { get; set; } = decimal.Zero;
        public short Duration { get; set; } = 0;

        public string? UserID { get; set; }
        public ApplicationUser? User { get; set; }
        public ICollection<DeviceAndAnalysisRelations>? DeviceAndAnalysisRelations { get; set; }
        public SubOrderAnalycesPatients? SubOrderAnalycesPatient { get; set; }
        public AnalycesPatients? AnalycesPatients { get; set; }
    }
}
