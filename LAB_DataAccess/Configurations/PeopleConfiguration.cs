using LAB_DataAccess.Data;
using LAB_DataAccess.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LAB_DataAccess.Configurations
{
    internal class PeopleConfiguration :  IEntityTypeConfiguration<Peoples>
    {
        public void Configure(EntityTypeBuilder<Peoples> builder)
        {
            builder.HasKey(e => e.PersonID);
            builder.HasOne(p => p.User)
        .WithOne(u => u.Person);

        }
    }
}
