using LAB_Buisness.DTOs.People;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_Buisness.DTOs.Doctors
{
    public class DoctorsFindDto
    {
        public ushort DoctorID { get; set; }

        public ushort SpecialzeName { get; set; }

        public PeopleFindDto? PersonInfo { get; set; }
    }
}
