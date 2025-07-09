using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_Buisness.DTOs
{
    public class ResultsUpdateDto
    {
        public int ResultID { get; set; }
        public string? AnalysisResult { get; set; }
        public string? Note { get; set; }
    }
}
