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

            builder.HasOne(x => x.Person).
                WithOne(x => x.Doctor)
                .HasForeignKey<Doctors>(x => x.PersonID)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Speciliaze)
                .WithMany(x => x.Doctors)
                .HasForeignKey(x => x.SpecialzeID);

            builder.HasMany(d => d.OrdersAnalacyces)
                   .WithOne(o => o.Doctor)
                   .HasForeignKey(o => o.DoctorID)
                   .IsRequired(false);

            builder.ToTable("Doctors");
        }
    }
}