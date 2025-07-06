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
    internal class DoctorsConfigurations
        : IEntityTypeConfiguration<Entities.Doctors>
    {
        public void Configure(EntityTypeBuilder<Doctors> builder)
        {
            builder.HasKey(k => k.DoctorID);

            builder.HasOne(d => d.Persons)
                .WithOne(p => p.Doctor)
                .HasForeignKey<Doctors>(d => d.PersonID)
                .IsRequired();

            builder.HasOne(d => d.Specialties)
                .WithMany(s => s.Doctors)
                .HasForeignKey(d => d.SpecialzeID);




            builder.HasOne(builder => builder.Senders)
                .WithOne(s => s.Doctor)
                .HasForeignKey<Senders>(s => s.SenderID)
                .IsRequired(false);


            // علاقة One-to-Many مع Orders
            builder.HasMany(d => d.ordersAnalacyces)
                   .WithOne(o => o.Doctor)
                   .HasForeignKey(o => o.DoctorID)
                   .IsRequired(); 

            // هذا يخلي المفتاح الأجنبي اختياري

            //builder.HasOne(a => a.Analyces)
            //       .WithMany(a => a.AnalycesPatient) // التغيير هنا
            //       .HasForeignKey(a => a.AnaliyseID);
        }

    }
}
