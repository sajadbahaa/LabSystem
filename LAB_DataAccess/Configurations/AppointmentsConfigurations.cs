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
    internal class AppointmentsConfigurations : IEntityTypeConfiguration<Appointments>
    {
        public void Configure(EntityTypeBuilder<Appointments> builder)
        {
            builder.HasKey(k => k.AppoitmentID);

            builder.HasOne(builder => builder.Order)
                .WithOne(builder => builder.Appointments)
                .HasForeignKey<Appointments>(a => a.OrderID);
        }





    }
}
