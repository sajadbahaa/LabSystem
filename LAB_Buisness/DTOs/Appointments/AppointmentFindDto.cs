using LAB_Buisness.DTOs.OrderAnalyses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_Buisness.DTOs.Appointments
{
    public class AppointmentFindDto
    {
        public int AppoitmentID { get; set; }

        public OrdersAnalacycesFindDto? OrderInfo { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string? Note { get; set; }


    }
}
