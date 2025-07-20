
namespace LAB_DataAccess.Entities
{
    public  class Speciliazees
    {
        public short SpeciliazeID { get; set; }
        public string Name { get; set; } = null!;

        public ICollection<Doctors> Doctors { get; set; } = new List<Doctors>();

    }
}
