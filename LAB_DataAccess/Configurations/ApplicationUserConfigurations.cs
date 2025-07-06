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
    internal class ApplicationUserConfigurations : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            // Table name (اختياري لو غيرت الاسم الافتراضي)
            builder.ToTable("ApplicationUsers");

            // علاقات خارجية (مثال: كل مستخدم عنده عدة طلبات تحليل)
            builder.HasMany(u => u.ordersAnalacyce)
                   .WithOne(o => o.User)
                   .HasForeignKey(o => o.UserID);

            builder.HasMany(u => u.daliyNotes)
                .WithOne(u => u.User)
                .HasForeignKey(u => u.UserID);

        }

    }
}
