using LAB_Buisness.DTOs.People;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_Buisness.DTOs
{
    public  class ApplicationUserFindDto
    {
        public string? UserID { get; set; } 
        public string ? UserName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public PeopleFindDto? PersonInfo { get; set; }
    }
}
