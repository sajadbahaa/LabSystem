using LAB_DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LAB_DataAccess.Configurations
{
    internal class PeopleConfigurations: IEntityTypeConfiguration<People>
    {


        public void Configure(EntityTypeBuilder<People> builder)
        {
            builder.HasKey(k => k.PersonID);


            // علاقة One-to-Many مع Orders
            builder.Property(x => x.Name).HasColumnType("nvarchar")
                  .HasMaxLength(50).IsRequired();
            builder.Property(x => x.Age).HasColumnType("tinyint").IsRequired(false);
            builder.Property(x => x.gender).HasColumnType("tinyint").IsRequired(false);

            builder.ToTable("People");



        }
    }
}