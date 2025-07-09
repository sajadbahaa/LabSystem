using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_Buisness.DTOs
{
    public class PeopleUpdateDto
    {
        public int PersonID { get; set; }
        public string? Name { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public byte Gender { get; set; }
        public DateTime Birth { get; set; }
        public string? UserID { get; set; }
    }
}
