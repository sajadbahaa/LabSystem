using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_Buisness.DTOs
{

    public  class OrderResultSingleDtos
    {
       public   int SubOrderID { get; set; }
        public ResultsDto Result { get; set; } = null!;
    }


}
