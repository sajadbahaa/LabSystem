using LAB_Buisness.DTOs.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_Buisness.DTOs.DailyNotes
{
    public class DaliyNotesFindDto
    {
        public int DaliyNoteID { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }

        public ApplicationUserFindDto? UserInfo { get; set; }

    }
}
