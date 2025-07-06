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
    internal class BloodTypesConfigurations : IEntityTypeConfiguration<BloodTypes>
    {
        public void Configure(EntityTypeBuilder<BloodTypes> builder)
        {

            builder.HasKey(k => k.BloodTypeID);

            builder.HasMany(p => p.People)
                   .WithOne(b => b.BloodType)
                   .HasForeignKey(p => p.BloodTypeID);
        }


    }
}
