using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_Buisness.DTOs.Analyses
{
    public class AnalycesUpdateDto
    {
        public int AnalyssisID { get; set; }
        public string? AnylysisName { get; set; }
        public string? Range { get; set; }
        public decimal? Price { get; set; }
        public ushort? Duration { get; set; }

        public string UserID { get; set; } = null!;
    }
}
