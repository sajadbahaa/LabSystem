using LAB_DataAccess.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LAB_DataAccess.Configurations
{
    internal class SenderConfigurations : IEntityTypeConfiguration<Senders>
    {
        public void Configure(EntityTypeBuilder<Senders> builder)
        {
            builder.HasKey(k => k.SenderID);
            builder.Property(s => s.Name).HasMaxLength(100).IsRequired();
            builder.Property(d => d.Description).HasMaxLength(100).IsRequired();
            builder.ToTable("Senders");
        
        }

    }
}