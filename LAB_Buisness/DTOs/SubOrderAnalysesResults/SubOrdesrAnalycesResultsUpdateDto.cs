using LAB_DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_Buisness.DTOs
{
    public  class SubOrdesrAnalycesResultsUpdateDto
    {
        public int ID { get; set; }

        public SubOrderAnalycesPatientsUpdateDto ? UpdateSubOrderAnalycePatientInfo { get; set; } 
        public ResultsUpdateDto? UpdateResultInfo { get; set; }
   
    }
}
