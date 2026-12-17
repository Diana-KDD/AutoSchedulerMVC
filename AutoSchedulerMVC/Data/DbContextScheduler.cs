using AutoSchedulerMVC.Models;
using AutoSchedulerMVC.Models.Configuration;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AutoSchedulerMVC.Data
{
    public class DbContextScheduler:IdentityDbContext<IdentityUser>
    {
        public DbSet<Specialty> Specialties { get; set; } = null!;
        public DbSet<Course> Courses { get; set; } = null!;
        public DbSet<Group> Groups { get; set; } = null!;
        public DbSet<Equipment> Equipments { get; set; } = null!;
        public DbSet<Subject> Subjects { get; set; } = null!;
        public DbSet<Curriculum> Curriculums { get; set; } = null!;
        public DbSet<Teacher> Teachers { get; set; } = null!;
        public DbSet<TeacherSubject> TeacherSubjects { get; set; } = null!;
        public DbSet<SubjectEquipments> SubjectEquipments { get; set; } = null!;
        public DbSet<Auditory> Auditories { get; set; } = null!;
        public DbSet<AuditoryEquipments> AuditoryEquipments { get; set; } = null!;
        public DbSet<ScheduleVariant> scheduleVariants { get; set; } = null!;
        public DbSet<Conflict> Conflicts { get; set; } = null!;
        public DbSet<ScheduleEntry> ScheduleEntries { get; set; } = null!;

        public DbContextScheduler(DbContextOptions<DbContextScheduler> option) : base(option) { }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            var config = new ConfigurationBuilder().AddJsonFile("appsettings.json")
                .SetBasePath(Directory.GetCurrentDirectory())
                .Build();
            optionsBuilder.UseSqlite(config.GetConnectionString("DefaultConnection"));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration(new SpecialtyConfiguration());
            modelBuilder.ApplyConfiguration(new CourseConfiguration());
            modelBuilder.ApplyConfiguration(new GroupConfiguration());
            modelBuilder.ApplyConfiguration(new EquipmentConfiguration());
            modelBuilder.ApplyConfiguration(new SubjectConfiguration());
            modelBuilder.ApplyConfiguration(new CurriculumConfiguration());
            modelBuilder.ApplyConfiguration(new TeacherConfiguration());
            modelBuilder.ApplyConfiguration(new TeacherSubjectConfiguration());
            modelBuilder.ApplyConfiguration(new SubjectEquipmentsConfiguration());
            modelBuilder.ApplyConfiguration(new AuditoryConfiguration());
            modelBuilder.ApplyConfiguration(new AuditoryEquipmentsConfiguration());
            modelBuilder.ApplyConfiguration(new ScheduleVariantConfiguration());
            modelBuilder.ApplyConfiguration(new ConflictConfiguration());
            modelBuilder.ApplyConfiguration(new ScheduleEntryConfiguration());
        }
    }
}
