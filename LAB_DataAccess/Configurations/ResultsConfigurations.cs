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
    internal class ResultsConfigurations : IEntityTypeConfiguration<Results>
    {

        public void Configure(EntityTypeBuilder<Results> builder)
        {
            builder.HasKey(k => k.ResultID);

            builder.HasOne(r => r.subOrdesrAnalycesResult)
                   .WithOne(s => s.ResultAnalyces)
                   .HasForeignKey<SubOrdesrAnalycesResults>(s => s.ResultAnalyceID);

        }

    }
}
