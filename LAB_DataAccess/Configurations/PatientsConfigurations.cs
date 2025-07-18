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
    internal class PatientsConfigurations : IEntityTypeConfiguration<Patients>
    {
        public void Configure(EntityTypeBuilder<Patients> builder)
        {
            builder.HasKey(k => k.PatientID);

            builder.Property(x => x.Note).HasColumnType("NVARCHar")
                .HasMaxLength(150).IsRequired(false);
            builder.Property(x=>x.PatientCode).HasColumnType("NVARCHar")
                .HasMaxLength(25).IsRequired(false);

            builder.HasOne(x => x.Person)
                .WithOne(x => x.Patient)
                .HasForeignKey<Patients>(x => x.PersonID).IsRequired();


            // علاقة One-to-Many مع Orders
            builder.HasMany(d => d.OrdersAnalacyces)
                   .WithOne(o => o.Patient)
                   .HasForeignKey(o => o.PatientID)
                   .IsRequired(); // لو D

        }

    }
}
