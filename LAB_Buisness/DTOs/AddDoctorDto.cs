using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_Buisness.DTOs
{
    public  class AddDoctorDto

    {
        public AddPeopleDto ?AddPersonDto { get; set; }
        public ushort  SpeciliazeID{ get; set; }
        public string ? UserID { get; set; }
       public short ? SenderID    { get; set; }
    }
}
