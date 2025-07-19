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

            //builder.Property(x => x.SpecialzeID).IsRequired();


            builder.HasOne(x => x.Person).
                WithOne(x => x.Doctor)
                .HasForeignKey<Doctors>(x => x.PersonID)
                .OnDelete(DeleteBehavior.Cascade);


            builder.HasOne(x => x.speciliaze)
                .WithMany(x => x.Doctors)
                .HasForeignKey(x => x.SpecialzeID);



            builder.HasOne(d => d.Senders)
                   .WithMany(s => s.Doctors)
                   .HasForeignKey(d => d.SenderID)
                   .IsRequired(false);

            builder.HasMany(d => d.ordersAnalacyces)
                   .WithOne(o => o.Doctor)
                   .HasForeignKey(o => o.DoctorID)
                   .IsRequired(false);

            builder.ToTable("Doctors");
        }


    }
}
