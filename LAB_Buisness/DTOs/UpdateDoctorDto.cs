using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace LAB_Buisness.DTOs
{
    public  class UpdateDoctorDto
    {
        //SpeciliazeID
        public ushort SpecialzeID { get; set; }
        public UpdatePeopleDto? UpdatePeopleDto { get; set; }
        public string? UserID { get; set; }
        public short? SenderID { get; set; }
    }
}
