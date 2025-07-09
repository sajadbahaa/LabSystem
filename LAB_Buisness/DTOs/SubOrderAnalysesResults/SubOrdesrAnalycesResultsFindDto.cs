using LAB_DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_Buisness.DTOs
{
    public  class SubOrdesrAnalycesResultsFindDto
    {
        public int ID { get; set; }

        public int SubOrderAnalycePatientID { get; set; }
        public SubOrderAnalycesPatientsFindDto? SubOrderAnalycePatientInfo { get; set; }
        public ResultsFindDto? ResultInfo { get; set; }
    }
}
