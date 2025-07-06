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
    internal class DeviceConfigurations : IEntityTypeConfiguration<Entities.Device>
    {
        public void Configure(EntityTypeBuilder<Devices> builder)
        {
            builder.HasKey(k => k.DeviceID);

            //builder.HasOne(a => a.Analyces)
            //       .WithMany(a => a.AnalycesPatient) // التغيير هنا
            //       .HasForeignKey(a => a.AnaliyseID);
            builder.HasMany(d => d.DeviceAndAnalysisRelations)
                       .WithOne(d => d.Device)
                       .HasForeignKey(d => d.DeviceID);

        }


    }
}
