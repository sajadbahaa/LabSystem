using LAB_Buisness.DTOs.Analyses;
using LAB_Buisness.DTOs.Devices;
using LAB_DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_Buisness.DTOs.DevicesAnalysesRelations
{
    internal class DeviceAndAnalysisRelationsFindDto
    {
        public ushort ID { get; set; }

        public DevicesFindDto? DeviceInfo { get; set; }
        public AnalycesFindDto? AnalyceInfo { get; set; }

    }
}
