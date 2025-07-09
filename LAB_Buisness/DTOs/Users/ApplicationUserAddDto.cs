using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_Buisness.DTOs.Users
{
    internal class ApplicationUserAddDto
    {
        public string? UserName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }

        public string? Password { get; set; }     // مطلوب لإنشاء الحساب
        public int PersonID { get; set; }
    }
}
