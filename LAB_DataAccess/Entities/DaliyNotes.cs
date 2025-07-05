
using LAB_DataAccess.Data;

namespace LAB_DataAccess.Entities
{
    public class DaliyNotes
    {
        public int DaliyNoteID { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }

        public string? UserID { get; set; }
        public ApplicationUser? User { get; set; }

    }
}
