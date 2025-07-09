using LAB_Buisness.DTOs.Doctors;
using LAB_Buisness.DTOs.Patients;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_Buisness.DTOs.OrderAnalyses
{
    public class OrdersAnalacycesFindDto
    {
        public int OrderID { get; set; }

        public PatientFindDto? PatientInfo { get; set; }
        public DoctorsFindDto? DoctorInfo { get; set; }
        public string? Notes { get; set; }

    }
}
