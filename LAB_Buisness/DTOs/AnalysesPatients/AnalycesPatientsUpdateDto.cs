using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_Buisness.DTOs
{
    internal class AnalycesPatientsUpdateDto
    {
        public int AnaliyseID { get; set; }
        public bool IsComplete { get; set; }
        public int AnylisePatientID { get; set; }
    }
}
