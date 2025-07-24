
using LAB_DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LAB_DataAccess.Configurations;

internal class ActivityLogsConfigurations : IEntityTypeConfiguration<ActivityLogs>
{
    public void Configure(EntityTypeBuilder<ActivityLogs> builder)
    {
        // تعريف المفتاح الأساسي
        builder.HasKey(a => a.AuditLogID);
    }
}