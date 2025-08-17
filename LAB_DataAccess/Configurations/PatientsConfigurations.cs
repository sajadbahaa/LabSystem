using LAB_DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LAB_DataAccess.Configurations
{
    internal class PatientsConfigurations : IEntityTypeConfiguration<Patients>
    {
        public void Configure(EntityTypeBuilder<Patients> builder)
        {
            builder.HasKey(k => k.PatientID);

            builder.Property(x => x.Notes)
                   .HasColumnType("NVARCHAR")
                   .HasMaxLength(150)
                   .IsRequired(false);

            builder.Property(x => x.PatientCode)
                   .HasColumnType("NVARCHAR")
                   .HasMaxLength(25)
                   .IsRequired();

            // علاقة One-to-One مع Person
            builder.HasOne(x => x.Person)
                   .WithOne(x => x.Patient)
                   .HasForeignKey<Patients>(x => x.PersonID)
                   .IsRequired();

            // علاقة One-to-Many مع Sender
            builder.HasOne(p => p.Senders)
                .WithOne(s => s.Patients)
                .HasForeignKey<Senders>(p => p.SenderID)
                .IsRequired(false);   // ← صارت Optional



            // علاقة One-to-Many مع Orders
            builder.HasMany(d => d.OrdersAnalacyces)
                   .WithOne(o => o.Patient)
                   .HasForeignKey(o => o.PatientID)
                   .IsRequired();
        }
    }

}
