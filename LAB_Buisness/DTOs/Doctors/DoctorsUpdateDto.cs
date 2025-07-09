using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_Buisness.DTOs.Doctors
{
    public class DoctorsUpdateDto
    {
        public ushort DoctorID { get; set; }

        public ushort SpecialzeID { get; set; }

        public string? UserID { get; set; }

    }
}
