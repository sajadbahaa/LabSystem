using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_Buisness.DTOs.Doctors
{
    public class DoctorsAddDto
    {
        public int PersonID { get; set; }
        public string? DoctorName { get; set; }
        public ushort SpecialzeID { get; set; }
        public string? UserID { get; set; }
        public ushort? SenderID { get; set; }
        public DateTime CreateAt { get; set; }
    }
}
