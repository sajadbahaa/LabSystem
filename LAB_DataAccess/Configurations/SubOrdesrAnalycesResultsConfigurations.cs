using LAB_DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LAB_DataAccess.Configurations;

internal class SubOrdesrAnalycesResultsConfigurations:   IEntityTypeConfiguration<SubOrdesrAnalycesResults>
{
    public void Configure(EntityTypeBuilder<SubOrdesrAnalycesResults> builder)
    {
        builder.HasKey(k => k.ID);

        builder.HasOne(s => s.ResultAnalyces)
               .WithOne(r => r.SubOrdesrAnalycesResult)
               .HasForeignKey<SubOrdesrAnalycesResults>(s => s.ResultAnalyceID);


            builder.HasOne(s => s.SubOrderAnalycesPatients)
                   .WithOne(sp => sp.subOrdesrAnalycesResult)
                   .HasForeignKey<SubOrdesrAnalycesResults>(s => s.SubOrderAnalycePatientID);

        }



    }
}
