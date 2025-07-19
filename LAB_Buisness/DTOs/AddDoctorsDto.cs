using LAB_DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_Buisness.DTOs
{
    public  class AddDoctorsDto
    {
        
        public string Name { get; set; }
        public ushort SpecialzeID { get; set; }
        public ushort? SenderID { get; set; }
        public DateTime CreateAt { get; set; }
        public string UserId { get; set; } = null!;


    }
}
