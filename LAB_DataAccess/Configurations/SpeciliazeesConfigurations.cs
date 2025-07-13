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
    internal class SpeciliazeesConfigurations : IEntityTypeConfiguration<Speciliazees>
    {
        public void Configure(EntityTypeBuilder<Speciliazees> builder)
        {
            builder.ToTable("Speciliazees");
            builder.HasKey(k => k.SpeciliazeID);
            builder.Property(s => s.SpeciliazeID).HasColumnType("SmallInt");
        }

    }
}
