using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_Buisness.DTOs
{
    public  class UpdateDoctorsDto
    {

        public string Name { get; set; } = string.Empty;
        public short speciliazeID { get; set;}
        public string UserId { get; set; } = null!;
        public  short ? SenderID { get; set; }
    }
}
