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

  public  class OrderAnalysesConfigurations : IEntityTypeConfiguration<OrdersAnalacyces>
    {
        public void Configure(EntityTypeBuilder<OrdersAnalacyces> builder)
        {
            builder.HasKey(k => k.OrderID);

            builder.HasOne(s => s.Patient)
                   .WithMany(r => r.OrdersAnalacyces)
                   .HasForeignKey(s => s.PatientID);

           

            builder.HasOne(o => o.Doctor)
                     .WithMany(d => d.ordersAnalacyces)
                     .HasForeignKey(o => o.DoctorID); // جعل المفتاح الأجنبي اختياري


            builder.HasOne(u => u.User)
                .WithMany(o => o.Orders)
                .HasForeignKey(x => x.UserID);

            builder.ToTable("OrdersAnalacyces");
        
        }

    }

}
