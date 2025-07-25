using LAB_DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LAB_DataAccess.Configurations
{
    internal class DailyNotesConfigurations : IEntityTypeConfiguration<DailyNotes>
    {
        public void Configure(EntityTypeBuilder<DailyNotes> builder)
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
