
namespace LAB_DataAccess.Entities
{
    public class Senders
    {
        public int SenderID { get; set; }
        public string SenderName { get; set; } = string.Empty;

        public Orders ?Orders { get; set; } 
    }
}