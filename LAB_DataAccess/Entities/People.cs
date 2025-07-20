using LAB_DataAccess.GenericRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_DataAccess.Entities
{
    public  class People
    {
        public  int PersonID { get; set; }
        public byte ? Age { get; set; }
        public string Name { get; set; } = string.Empty;
        public byte ? gender { get; set; }

        public Patients? Patient { get; set; }

        public Doctors? Doctor { get; set;}

    }
}
