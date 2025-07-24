using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_Buisness.DTOs
{
    public class OrderResultAnalyzeDtos
    {
        public int OrderID { get; set; }
        public List<ResultsDto> ResultAnalyzes { get; set; } = new();
    }


}
