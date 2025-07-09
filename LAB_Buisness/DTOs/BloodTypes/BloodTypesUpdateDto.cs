using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_Buisness.DTOs.BloodTypes
{
    internal class BloodTypesUpdateDto
    {
        public byte BloodTypeID { get; set; }

        public string? BloodTypeName { get; set; }
    }
}
