
namespace LAB_DataAccess.Entities
{
    public class Senders
    {
        public short SenderID { get; set; }
        public string SenderName { get; set; } = string.Empty;

        public virtual ICollection<Doctors> Doctors { get; set; } = new HashSet<Doctors>();
    }
}
