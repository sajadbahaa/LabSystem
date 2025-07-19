
namespace LAB_DataAccess.Entities
{
    public class Senders
    {
        public short SenderID { get; set; }
        public string Name { get; set; } = string.Empty;

        public string ?  Description { get; set; }
        public virtual ICollection<Doctors> Doctors { get; set; } = new HashSet<Doctors>();
    }
}
