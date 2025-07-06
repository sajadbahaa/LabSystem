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
    internal class AnalycesPatientsConfigurations : IEntityTypeConfiguration<AnalycesPatients>
    {
        public void Configure(EntityTypeBuilder<AnalycesPatients> builder)
        {
            builder.HasKey(k => k.AnylisePatientID);

            builder.HasOne(a => a.SubOrderAnalycesPatient)
                   .WithOne(a => a.AnalycesPatients)
                   .HasForeignKey<SubOrderAnalycesPatients>(a => a.PatientAnaliseID);
        }

    }
}
