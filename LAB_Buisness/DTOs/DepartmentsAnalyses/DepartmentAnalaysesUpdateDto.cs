using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_Buisness.DTOs
{
    public  class DepartmentAnalaysesUpdateDto
    {

        public ushort Department_AnalysisID { get; set; }
        // we change CategoryName into Department_AnalysisName
        public string? Department_AnalysisName { get; set; }

    }
}
