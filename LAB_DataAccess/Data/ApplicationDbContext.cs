using LAB_DataAccess.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LAB_DataAccess.Data
{
    public class ApplicationDbContext :IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) {}

        public DbSet<Speciliazees> speciliazees { get; set; }
        public DbSet<Senders> Senders { get; set; }
        public DbSet<Analyces> Analyces { get; set; }
        public DbSet<Patients> Patients { get; set; }
        public DbSet<Doctors> Doctors { get; set; }
        public DbSet<Orders> OrdersAnalacyces { get; set; }
        public DbSet<DailyNotes> DailyNotes { get; set; }
        public DbSet<Categories> Categories { get; set; }
        public DbSet<AnalycesPatients> AnalycesPatients { get; set; }
        public DbSet<Appointments> Appointments { get; set; }
        public DbSet<SubOrderAnalycesPatients> SubOrderAnalyzesPatients { get; set; }
        public DbSet<SubOrdesrAnalycesResults> SubOrdesrAnalycesResults { get; set; }
        public DbSet<Results> Results { get; set; }
        public DbSet<DeviceAndAnalysisRelations> DeviceAndAnalysisRelations { get; set; }
        public DbSet<Devices> Devices { get; set; }
        public DbSet<ActivityLogs> ActivityLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        }
    }
}
