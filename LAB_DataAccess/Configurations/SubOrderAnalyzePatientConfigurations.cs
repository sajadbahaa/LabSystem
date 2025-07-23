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
    public  class SubOrderAnalyzePatientConfigurations : IEntityTypeConfiguration<SubOrderAnalycesPatients>
    {
        public void Configure(EntityTypeBuilder<SubOrderAnalycesPatients> builder)
        {
            builder.HasKey(k => k.SubOrderAnalycePatientID);
            //builder.HasOne(r => r.subOrdesrAnalycesResult)
            //       .WithOne(s => s.SubOrderAnalycesPatients)
            //       .HasForeignKey<SubOrdesrAnalycesResults>(s => s.SubOrderAnalycePatientID);

          
            
            builder.HasOne(builder => builder.Order)
                .WithMany(builder => builder.SubOrderAnalycesPatients)
                .HasForeignKey(k => k.OrderID);

            builder.HasOne(a => a.AnalycesPatients)
                .WithOne(s => s.SubOrderAnalycesPatient)
                .HasForeignKey<SubOrderAnalycesPatients>(i => i.PatientAnaliseID);

            builder.ToTable("SubOrderAnalycesPatients");



        }


    }
}
