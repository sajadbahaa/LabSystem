
using LAB_DataAccess.Data;

namespace LAB_DataAccess.Entities
{
    public class UsersActivitys
    {
        public int UserActivityID { get; set; }
        public string? Text { get; set; }
        public DateTime Date { get; set; }

        public string? UserID { get; set; }
        public ApplicationUser? User { get; set; }

        public byte ActionID { get; set; }
        public Action? Action { get; set; }

        public ushort EntityTypeID { get; set; }
        public EntityTypes? EntityType { get; set; }
    }
}
