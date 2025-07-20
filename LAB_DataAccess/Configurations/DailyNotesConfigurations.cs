using LAB_DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LAB_DataAccess.Configurations
{
    internal class DailyNotesConfigurations : IEntityTypeConfiguration<DaliyNotes>
    {
        public void Configure(EntityTypeBuilder<DaliyNotes> builder)
        {
            builder.HasKey(n => n.DaliyNoteID);

            builder.HasOne(n => n.User)
                .WithMany()
                .HasForeignKey(n => n.UserID)
                .IsRequired();

            builder.ToTable("DailyNotes");
        }
    }
}
