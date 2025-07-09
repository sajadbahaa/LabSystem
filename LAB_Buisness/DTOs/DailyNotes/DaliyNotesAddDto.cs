using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_Buisness.DTOs.DailyNotes
{
    public class DaliyNotesAddDto
    {
        public string? Title { get; set; }
        public string? Description { get; set; }

        public string? UserID { get; set; }
    }
}
