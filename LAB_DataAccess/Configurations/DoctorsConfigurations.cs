using LAB_DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LAB_DataAccess.Configurations
{
    internal class DoctorsConfigurations
        : IEntityTypeConfiguration<Doctors>
    {
        public void Configure(EntityTypeBuilder<Doctors> builder)
        {
            builder.HasKey(k => k.DoctorID);

            builder.HasOne(d => d.Senders)
                   .WithMany(s => s.Doctors)
                   .HasForeignKey(d => d.SenderID)
                   .IsRequired(false);

            builder.HasMany(d => d.ordersAnalacyces)
                   .WithOne(o => o.Doctor)
                   .HasForeignKey(o => o.DoctorID)
                   .IsRequired();
        }


    }
}
