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

            builder.HasOne(d => d.Persons)
                .WithOne(p => p.Patient)
                .HasForeignKey<Patients>(d => d.PersonID)
                .IsRequired(); // mandatory relationship


            // علاقة One-to-Many مع Orders
            builder.HasMany(d => d.ordersAnalacyces)
                   .WithOne(o => o.Patient)
                   .HasForeignKey(o => o.PatientID)
                   .IsRequired(); // لو D

        }

    }
}
