
namespace LAB_DataAccess.Entities
{
    // we change name class from Categoryes into DepartmentAnalayses.

    public class DepartmentAnalayses
    {
        // we change DepartmentAnaylzeID into    Department_AnalysisID 
        public ushort Department_AnalysisID { get; set; }
        // we change CategoryName into Department_AnalysisName
        public string? Department_AnalysisName { get; set; }
// change here with fk many 
        public ICollection<Analyces> Analyses { get; set; } = new List<Analyces>();
    }
}
