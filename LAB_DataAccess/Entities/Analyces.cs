namespace LAB_DataAccess.Entities
{
    public class Analyces
    {
        public int AnalyssisID { get; set; }

        public short CategoryID { get; set; }
        public Categories Categories { get; set; } = null!;

        public string AnylysisName { get; set; } = null!;
        public string Range { get; set; } = null!;
        public decimal Price { get; set; } = decimal.Zero;
        public short Duration { get; set; } = 0;

        public string UserID { get; set; } = null!;
        public ApplicationUser User { get; set; } = null!;

        public ICollection<DeviceAndAnalysisRelations>? DeviceAndAnalysisRelations { get; set; } = new List<DeviceAndAnalysisRelations>() ;
        public SubOrderAnalycesPatients ?SubOrderAnalycesPatient { get; set; }

        public AnalycesPatients AnalycesPatients { get; set; } = null!;
    }
}
