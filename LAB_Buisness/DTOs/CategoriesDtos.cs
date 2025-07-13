using LAB_DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_Buisness.DTOs
{
    public class CategoriesDtos
    {
        public ushort CategoryID { get; set; }
        public string? CategoryName { get; set; }
    }
}
