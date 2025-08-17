using LAB_DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LAB_DataAccess.Configurations;

public  class OrderAnalysesConfigurations : IEntityTypeConfiguration<Orders>
{
    public void Configure(EntityTypeBuilder<Orders> builder)
    {
        builder.HasKey(k => k.OrderID);

        builder.HasOne(s => s.Patient)
               .WithMany(r => r.OrdersAnalacyces)
               .HasForeignKey(s => s.PatientID);

        builder.HasOne(o => o.Doctor)
                 .WithMany(d => d.OrdersAnalacyces)
                 .HasForeignKey(o => o.DoctorID);

        builder.HasOne(u => u.User)
            .WithMany(o => o.Orders)
            .HasForeignKey(x => x.UserID);

        builder.HasOne(x => x.Senders)
            .WithOne(o => o.Orders)
            .HasForeignKey<Orders>(x => x.SenderID).
            IsRequired(false);


        builder.ToTable("Orders");
    }
}