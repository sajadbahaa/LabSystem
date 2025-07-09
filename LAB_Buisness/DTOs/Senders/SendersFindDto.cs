using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_Buisness.DTOs.Senders
{
    public class SendersFindDto
    {
        public ushort SenderID { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }

    }
}
