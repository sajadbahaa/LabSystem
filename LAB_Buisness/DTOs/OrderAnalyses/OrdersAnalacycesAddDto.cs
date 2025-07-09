using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_Buisness.DTOs.OrderAnalyses
{
    public class OrdersAnalacycesAddDto
    {
        public int PatientID { get; set; }

        public ushort? DoctorID { get; set; }

        public DateTime CreateAt { get; set; }

        public string? UserID { get; set; }

        public string? Notes { get; set; }

    }

}
