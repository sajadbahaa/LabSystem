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
    internal class DeviceAndAnalysisRelationsConfigurations : IEntityTypeConfiguration<DeviceAndAnalysisRelations>
    {
        public void Configure(EntityTypeBuilder<DeviceAndAnalysisRelations> builder)
        {

            builder.HasKey(k => k.ID);

            builder.HasOne(d => d.Analysis)
                   .WithMany(a => a.DeviceAndAnalysisRelations)
                   .HasForeignKey(d => d.AnalysisID);

            builder.HasOne(d => d.Device)
                   .WithMany(d => d.DeviceAndAnalysisRelations)
                   .HasForeignKey(d => d.DeviceID);

            builder.ToTable("DeviceAndAnalysisRelations");
        }


    }
}
