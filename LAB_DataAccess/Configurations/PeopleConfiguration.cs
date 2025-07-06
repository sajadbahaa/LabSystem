using LAB_DataAccess.Data;
using LAB_DataAccess.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace LAB_DataAccess.Configurations
{
    internal class PeopleConfiguration :  IEntityTypeConfiguration<People>
    {
        public void Configure(EntityTypeBuilder<People> builder)
        {


            builder.HasKey(k => k.PersonID);

            builder.HasOne(d => d.BloodType)
                .WithMany(p => p.People)
                .HasForeignKey(d => d.BloodTypeID);

        }
    }
}
