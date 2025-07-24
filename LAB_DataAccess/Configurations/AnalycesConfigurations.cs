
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
    internal class AnalycesConfigurations : IEntityTypeConfiguration<Analyces>
    {
        public void Configure(EntityTypeBuilder<Analyces> builder)
        {
            builder.HasKey(a => a.AnalyssisID);

            builder.Property(builder => builder.CategoryID).HasColumnName("CategoryID");
            builder.HasOne(a => a.Categories)
                   .WithMany(c => c.Analyces)
                   .HasForeignKey(a => a.CategoryID);

            //builder.HasOne(a => a.SubOrderAnalycesPatient)
            //        .WithOne(a => a.Analyce)
            //        .HasForeignKey<SubOrderAnalycesPatients>(a => a.AnalyceID);

            builder.HasMany(a => a.DeviceAndAnalysisRelations)
                   .WithOne(d => d.Analysis)
                   .HasForeignKey(d => d.AnalysisID);

            builder.Property(x => x.Price)
                .HasColumnType("smallmoney");

        }


    }
}
