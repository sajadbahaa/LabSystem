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
    internal class DailyNotesConfigurations : IEntityTypeConfiguration<DaliyNotes>
    {

        public void Configure(EntityTypeBuilder<DaliyNotes> builder)
        {
            builder.HasKey(k => k.DaliyNoteID);

            builder.HasOne(u => u.User)
                .WithMany(d => d.DaliyNotes).
                HasForeignKey(fk => fk.UserID).IsRequired();
            builder.ToTable("DaliyNotes");
        }
    }
}
