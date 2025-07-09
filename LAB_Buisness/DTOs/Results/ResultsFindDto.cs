using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_Buisness.DTOs.Results
{
    public class ResultsFindDto
    {
        public int ResultID { get; set; }
        public DateTime Date { get; set; }
        public string? AnalysisResult { get; set; }
        public string? Note { get; set; }
    }
}
