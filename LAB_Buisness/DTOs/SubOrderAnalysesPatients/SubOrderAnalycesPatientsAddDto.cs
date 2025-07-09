using LAB_DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_Buisness.DTOs.SubOrderAnalysesPatients
{
    public class SubOrderAnalycesPatientsAddDto
    {
        public int SubOrderAnalycePatientID { get; set; }

        public int OrderID { get; set; }
        public int PatientAnaliseID { get; set; }

    }
}
