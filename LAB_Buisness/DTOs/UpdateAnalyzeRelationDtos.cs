using LAB_DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_Buisness.DTOs
{
    public  class UpdateAnalyzeRelationDtos
    {
        public short CategoryID { get; set; }
        public string AnylysisName { get; set; } = string.Empty;
        public string Range { get; set; } = string.Empty;
        public decimal Price { get; set; } = decimal.Zero;
        public short Duration { get; set; } = 0;
        public string UserID { get; set; } = null!;
    }
}
