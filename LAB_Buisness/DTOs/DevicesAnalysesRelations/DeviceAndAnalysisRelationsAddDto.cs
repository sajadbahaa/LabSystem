using LAB_DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_Buisness.DTOs.DevicesAnalysesRelations
{
    internal class DeviceAndAnalysisRelationsAddDto
    {

        public int AnalysisID { get; set; }

        public ushort DeviceID { get; set; }

    }
}
