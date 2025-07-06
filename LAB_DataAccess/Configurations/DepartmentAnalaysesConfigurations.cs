using LAB_DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_DataAccess.Configurations
{
    internal class DepartmentAnalaysesConfigurations : IEntityTypeConfiguration<DepartmentAnalayses>
    {
        public void Configure(EntityTypeBuilder<DepartmentAnalayses> builder)
        {
            builder.ToTable("Categories");
            builder.Property(c => c.Department_AnalysisID).HasColumnName("CategoryID");
            builder.Property(c => c.Department_AnalysisName).HasColumnName("CategoryName");

            builder.HasKey(k => k.Department_AnalysisID);


        }

    }
}
