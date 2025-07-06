
namespace LAB_DataAccess.Entities
{
    public class BloodTypes
    {
        public byte BloodTypeID { get; set; }
        public string? BloodTypeName { get; set; }
    
        public ICollection<People>? People { get; set; } = new List<People>();

    }
}
