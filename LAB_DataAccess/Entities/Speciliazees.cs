using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_DataAccess.Entities
{
    public class Speciliazees
    {
        public ushort SpeciliazeID { get; set; }
        public string? Name { get; set; }
       
        public virtual ICollection<Doctors>? Doctors { get; set; } = new List<Doctors>();
    }
}
