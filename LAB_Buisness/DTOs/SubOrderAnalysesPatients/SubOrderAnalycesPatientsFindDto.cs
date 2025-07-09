using LAB_Buisness.DTOs.AnalysesPatients;
using LAB_Buisness.DTOs.OrderAnalyses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_Buisness.DTOs.SubOrderAnalysesPatients
{
    public class SubOrderAnalycesPatientsFindDto
    {
        public int SubOrderAnalycePatientID { get; set; }

        public OrdersAnalacycesFindDto? OrderInfo { get; set; }
        public AnalycesPatientsFindDto? PatientAnaliseInfo { get; set; }

    }
}
