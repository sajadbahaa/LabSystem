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
    internal class DepartmentAnalaysesConfigurations : IEntityTypeConfiguration<Categories>
    {
        public void Configure(EntityTypeBuilder<Categories> builder)
        {
            builder.ToTable("Categories");
            builder.Property(c => c.CategoryID).HasColumnType("SmallInt");
            builder.Property(c => c.CategoryName).HasColumnName("CategoryName");

            builder.HasKey(k => k.CategoryID);


        }

    }
}
