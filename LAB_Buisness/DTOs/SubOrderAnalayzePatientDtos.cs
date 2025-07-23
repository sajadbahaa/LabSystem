using LAB_DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_Buisness.DTOs
{
    public  class SubOrderAnalayzePatientDtos
    {
        public int OrderID { get; set; }
        public AnalzePatientDtos analycesPatients { get; set; } = null!;
    }
}

