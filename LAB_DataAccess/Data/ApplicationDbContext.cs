using LAB_DataAccess.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LAB_DataAccess.Data
{
    public class ApplicationDbContext :IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) {}

        public DbSet<Senders> Senders { get; set; }
        public DbSet<Analyces> Analyces { get; set; }
        public DbSet<Speciliazees> Speciliazees { get; set; }
        public DbSet<Peoples> Peoples { get; set; }
        public DbSet<BloodTypes> BloodTypes { get; set; }
        public DbSet<Patients> Patients { get; set; }
        public DbSet<Doctors> Doctors { get; set; }
        public DbSet<OrdersAnalacyces> OrdersAnalacyces { get; set; }
        public DbSet<DaliyNotes> DaliyNotes { get; set; }
        public DbSet<DepartmentAnalayses> DepartmentAnalayses { get; set; }
        public DbSet<AnalycesPatients> AnalycesPatients { get; set; }
        public DbSet<Appointments> Appointments { get; set; }
        public DbSet<SubOrderAnalycesPatients> SubOrderAnalyzesPatients { get; set; }
        public DbSet<SubOrdesrAnalycesResults> SubOrdesrAnalycesResults { get; set; }
        public DbSet<Results> Results { get; set; }
        public DbSet<DeviceAndAnalysisRelations> DeviceAndAnalysisRelations { get; set; }
        public DbSet<Devices> Devices { get; set; }
        

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        }
    }
}
