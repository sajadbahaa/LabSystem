using LAB_Buisness.DTOs.Analyses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_Buisness.DTOs.AnalysesPatients
{
    public class AnalycesPatientsFindDto
    {
        public bool IsComplete { get; set; }
        public int AnylisePatientID { get; set; }
        AnalycesFindDto? AnalycesInfo { get; set; }

    }
}
