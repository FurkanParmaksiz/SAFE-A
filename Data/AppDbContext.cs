using Microsoft.EntityFrameworkCore;

namespace SafeA.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<PatientProfile> PatientProfiles { get; set; }
        public DbSet<ClinicalAssessment> ClinicalAssessments { get; set; }
        public DbSet<TreatmentPlan> TreatmentPlans { get; set; }

        // Veritabanı dosyası exe'nin yanında oluşur
        public static readonly string DbPath = Path.Combine(AppContext.BaseDirectory, "safea.db");

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlite("Data Source=" + DbPath);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PatientProfile>(e =>
            {
                e.HasIndex(p => p.NationalId).IsUnique();
                e.Property(p => p.NationalId).HasMaxLength(11).IsRequired();
                e.Property(p => p.FirstName).HasMaxLength(50).IsRequired();
                e.Property(p => p.LastName).HasMaxLength(50).IsRequired();

                e.HasMany(p => p.Assessments)
                 .WithOne(a => a.PatientProfile)
                 .HasForeignKey(a => a.PatientProfileId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<ClinicalAssessment>()
                .HasOne(a => a.TreatmentPlan)
                .WithOne(t => t.ClinicalAssessment)
                .HasForeignKey<TreatmentPlan>(t => t.ClinicalAssessmentId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
