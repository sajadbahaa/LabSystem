using LAB_DataAccess.Entities;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_Buisness.DTOs
{
    public  class AddAnalyzeDeviceRelationDtos
    {
        public int AnalysisID { get; set; }
        public short DeviceID { get; set; }

    }
}
