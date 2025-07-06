namespace LAB_DataAccess.Entities
{
    public class Analyces
    {
        public int AnalyssisID { get; set; }

        public ushort DepartmentAnaylzeID { get; set; }
        public DepartmentAnalayses ? DepartmentAnalyse { get; set; }

        public string? AnylysisName { get; set; }
        public string? Range { get; set; }
        public decimal? Price { get; set; }
        public ushort? Duration { get; set; }

        public string UserID { get; set; } = null!;
        public ApplicationUser User { get; set; } = null!;
        public ICollection< DeviceAndAnalysisRelations>? DeviceAndAnalysisRelations { get; set; } = new List<DeviceAndAnalysisRelations>();
        public SubOrderAnalycesPatients ?SubOrderAnalycesPatient { get; set; }
    
    }
}
