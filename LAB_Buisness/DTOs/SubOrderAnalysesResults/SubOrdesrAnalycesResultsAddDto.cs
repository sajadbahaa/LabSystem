using LAB_DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_Buisness.DTOs
{
    public  class SubOrdesrAnalycesResultsAddDto
    {
        public int ID { get; set; }

        public int SubOrderAnalycePatientID { get; set; }
        
        public int ResultAnalyceID { get; set; }
    }
}
