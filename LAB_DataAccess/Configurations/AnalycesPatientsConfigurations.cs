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
    public  class AnalycesPatientsConfigurations : IEntityTypeConfiguration<AnalycesPatients>
    {
        public void Configure(EntityTypeBuilder<AnalycesPatients> builder)
        {
            builder.HasKey(k => k.AnylisePatientID);

            builder.HasOne(x => x.Analyces)
                .WithOne(a => a.AnalycesPatients)
                .HasForeignKey<AnalycesPatients>(x => x.AnaliyseID);
            builder.ToTable("AnalycesPatients");

        }

    }
}
