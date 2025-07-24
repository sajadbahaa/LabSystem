using LAB_DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LAB_DataAccess.Configurations;

internal class ResultsConfigurations : IEntityTypeConfiguration<Results>
{

    public void Configure(EntityTypeBuilder<Results> builder)
    {
        builder.HasKey(k => k.ResultID);

        builder.HasOne(r => r.SubOrdesrAnalycesResult)
               .WithOne(s => s.ResultAnalyces)
               .HasForeignKey<SubOrdesrAnalycesResults>(s => s.ResultAnalyceID);
    }
}
