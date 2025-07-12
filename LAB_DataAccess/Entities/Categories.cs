
namespace LAB_DataAccess.Entities
{
    public class Categories
    {
        public short CategoryID { get; set; }
        public string? CategoryName { get; set; }
        public ICollection<Analyces>? Analyces { get; set; } = [];
    }
}
