using LAB_DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LAB_DataAccess.Configurations
{
    internal class BloodTypesConfigurations : IEntityTypeConfiguration<BloodTypes>
    {
        public void Configure(EntityTypeBuilder<BloodTypes> builder)
        {
            builder.HasKey(k => k.BloodTypeID);

            builder.HasMany(b => b.Patients)
                   .WithOne(p => p.BloodTypes)    // Navigation Property صح
                   .HasForeignKey(p => p.BloodTypeID);
        }
    }

}
